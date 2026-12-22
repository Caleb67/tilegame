
using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlaceTile : NetworkBehaviour {
    [SerializeField] ErrorPrompt errorPrompt;
    [SerializeField] float spamDelay;

    [Header("Cursor Messages")]
    [TextArea(3, 3)]
    [SerializeField] String notEnoughResources;
    [TextArea(3, 3)]
    [SerializeField] String missingEssence;
    [TextArea(3, 3)]
    [SerializeField] String notEnoughInventorySpace;
    [TextArea(3, 3)]
    [SerializeField] String cannotPlaceInBackground;
    [TextArea(3, 3)]
    [SerializeField] String cannotPlaceInForeground;

    const String SUCCESS_PROMPT = "SUCCESS SHOULDNT SHOW ERROR";
    String GetInvErrorPrompt(InvResult result) => result switch {
        InvResult.NO_ITEMS => this.notEnoughResources,
        InvResult.NO_ESSENCE => this.missingEssence,
        InvResult.NO_SPACE => this.notEnoughInventorySpace,
        InvResult.SUCCESS => SUCCESS_PROMPT,
        _ => throw new NotImplementedException("hey fix this")
    };

    [Space(10)]
    [Header("Tile Info")]
    [SerializeField] GlobalItemInfo globalItemInfo;

    public NetworkVariable<bool> isBackground = new(value: false,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );

    public NetworkVariable<Vector3> cursorPosition = new(value: new(0, 0),
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );

    public NetworkVariable<int> index = new(value: 1,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );

    Vector2Int lastPlacedPosition = default;
    bool canPlaceTile = true;

    Grid grid;

    PlayerController playerController;

    public override void OnNetworkSpawn() {
        this.grid = FindAnyObjectByType<WorldGridTag>().GetComponent<Grid>();
        if (this.IsOwner) OnClientsideNetworkSpawn();
        base.OnNetworkSpawn();
    }

    protected override void OnNetworkPostSpawn() {
        base.OnNetworkPostSpawn();
    }

    IEnumerator RequestInventory() {
        while (GameData.s_serverboundRPCs == null) {
            Debug.Log("serverboundRPCs not loaded yet");
            yield return null;
        }
        GameData.s_serverboundRPCs.RequestInventoryRpc();
    }

    void OnClientsideNetworkSpawn() {
        StartCoroutine(RequestInventory());
    }

    public override void OnNetworkObjectParentChanged(NetworkObject parentNetworkObject) {
        if (this.IsOwner) {
            this.playerController = GetComponentInParent<PlayerController>();
            this.playerController.SetCursor(this);
            GameData.s_myCursor = this;
        }
    }

    public void SelectPrevTile() {
        if (!CanManage()) return;

        this.index.Value = TileManager.s_instance.FindPreviousPlaceableIdx(
            this.index.Value
        );
    }
    public void SelectNextTile() {
        if (!CanManage()) return;

        this.index.Value = TileManager.s_instance.FindNextPlaceableIdx(
            this.index.Value
        );
    }

    public void SelectTile(int tileId) {
        if (!CanManage()) return;

        var tileEntry = TileManager.s_instance.entries[tileId];

        if (tileEntry.placeable) this.index.Value = tileId;
    }

    public void PutTile() {
        if (!CanManage()) return;

        var chunkManager = ClientChunkManager.s_instance;

        var mouseWorldPos = GetMouseWorld();
        var targetTilePos = (Vector2Int)this.grid.WorldToCell(mouseWorldPos);
        if (!CanPlaceTile(targetTilePos)) return;

        var (_, originalTile) = chunkManager.chunkEditor.GetTile(
            targetTilePos, this.isBackground.Value
        );

        var testInventory = PlayerData.s_instance.inventory.Clone();
        var result = PlaceTileVerifier.CanObtainResourcesFromTile(
            testInventory, originalTile
        );
        if (result is not InvResult.SUCCESS) {
            this.errorPrompt.ShouldShow(GetInvErrorPrompt(result));
            return;
        }

        var newTileId = (byte)this.index.Value;
        var TILE_MANAGER = TileManager.s_instance;
        var newTileEntry = TILE_MANAGER.entries[newTileId];

        result = PlaceTileVerifier.CanSpendResourcesForTile(testInventory, newTileId);
        if (result is not InvResult.SUCCESS) {
            this.errorPrompt.ShouldShow(GetInvErrorPrompt(result));
            return;
        }

        var exclusivity = newTileEntry.exclusivity;

        switch (exclusivity, this.isBackground.Value) {
            case (TileExclusivity.ForegroundOnly, true):
                this.errorPrompt.ShouldShow(this.cannotPlaceInBackground);
                return;
            case (TileExclusivity.BackgroundOnly, false):
                this.errorPrompt.ShouldShow(this.cannotPlaceInForeground);
                return;
            default: break;
        }

        chunkManager.chunkEditor.PutTile(
            targetTilePos,
            newTileId,
            this.isBackground.Value,
            true
        );
        this.lastPlacedPosition = targetTilePos;
        PlayerData.s_instance.inventory.ReplaceWith(testInventory);
        StartCursorSpamDelay();
    }
    public void EraseTile() {
        if (!CanManage()) return;

        var chunkManager = ClientChunkManager.s_instance;

        var mouseWorldPos = GetMouseWorld();
        var targetTilePos = (Vector2Int)this.grid.WorldToCell(mouseWorldPos);
        if (!CanPlaceTile(targetTilePos)) {
            return;
        }

        var TILE_MANAGER = TileManager.s_instance;

        var emptyTile = this.isBackground.Value
            ? TILE_MANAGER.backgroundEmptyID
            : TILE_MANAGER.foregroundEmptyID;

        var (_, originalTile) = chunkManager.chunkEditor.GetTile(
            targetTilePos, this.isBackground.Value
        );
        if (originalTile == emptyTile) return;

        var testInventory = PlayerData.s_instance.inventory.Clone();
        var result = PlaceTileVerifier.CanObtainResourcesFromTile(
            testInventory, originalTile
        );
        if (result is not InvResult.SUCCESS) {
            this.errorPrompt.ShouldShow(GetInvErrorPrompt(result));
            return;
        }

        chunkManager.chunkEditor.EraseTile(
            targetTilePos,
            this.isBackground.Value,
            true
        );

        this.lastPlacedPosition = targetTilePos;
        PlayerData.s_instance.inventory.ReplaceWith(testInventory);
        StartCursorSpamDelay();
    }
    public void PickTile() {
        if (!CanManage()) return;

        var chunkManager = ClientChunkManager.s_instance;

        var mouseWorldPos = GetMouseWorld();
        var targetTilePos = (Vector2Int)this.grid.WorldToCell(mouseWorldPos);



        var (success, tileId) = chunkManager.chunkEditor.GetTile(
            targetTilePos,
            this.isBackground.Value
        );
        if (!success) return;
        SelectTile(tileId);
    }

    void StartCursorSpamDelay() {
        this.canPlaceTile = false;
        StartCoroutine(CursorSpamDelay());
    }
    IEnumerator CursorSpamDelay() {
        var timeSince = 0.0f;

        while (timeSince < this.spamDelay) {
            timeSince += Time.deltaTime;
            yield return null;
        }
        this.canPlaceTile = true;
        yield return null;
    }

    bool CanManage() => this.IsOwner && this.IsSpawned;
    bool CanPlaceTile(Vector2Int pos) => this.canPlaceTile || pos != this.lastPlacedPosition;

    Vector3 GetMouseWorld() {
        var mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 0 - Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mouseScreenPos);
    }

    void Update() {
        if (!CanManage()) return;
        if (!Application.isFocused) return;
        this.cursorPosition.Value = GetMouseWorld();
    }

}