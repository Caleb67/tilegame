using System;
using Unity.Cinemachine;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerController : NetworkBehaviour {
    [Header("Player")]
    [SerializeField] float landMoveSpeed;
    [SerializeField] float waterMoveSpeed;

    [Space(10)]
    [SerializeField] float timeBeforeCanEditWorld;

    [Header("Keybindings")]
    [Space(5)]
    [SerializeField] KeyCode save;
    [SerializeField] KeyCode showInventory;
    [SerializeField] KeyCode showTileSelection;

    [Space(10)]

    [SerializeField] KeyCode placeTile;
    [SerializeField] KeyCode eraseTile;
    [SerializeField] KeyCode pickTile;
    [Space(2)]
    [SerializeField] KeyCode selectPrevTile;
    [SerializeField] KeyCode selectNextTile;
    [SerializeField] KeyCode switchToBackground;
    [SerializeField] KeyCode switchToForeground;


    [Header("Camera")]
    [SerializeField] float zoomSpeed;
    [SerializeField] float maxCameraSize;
    [SerializeField] float minCameraSize;
    [SerializeField] CinemachineCamera camera;

    [Header("Data")]
    [SerializeField] PlayerData playerData;
    [SerializeField] ServerboundRPCs serverboundRPCs;

    PlaceTile cursor;
    NetworkRigidbody2D body;
    UIManager uiManager;
    float curMoveSpeed;

    bool canEditWorldNow = false;


    public void SetSwimming(bool value) {
        this.curMoveSpeed = value
            ? this.waterMoveSpeed
            : this.landMoveSpeed;
    }


    void Start() {
        Invoke(nameof(AllowEditingWorld), this.timeBeforeCanEditWorld);
    }

    public override void OnNetworkSpawn() {
        if (this.IsOwner) OnOwnersideNetworkSpawn();

        this.curMoveSpeed = this.landMoveSpeed;

        base.OnNetworkSpawn();
    }

    void OnOwnersideNetworkSpawn() {
        this.body = GetComponent<NetworkRigidbody2D>();
        this.camera = FindAnyObjectByType<CinemachineCamera>();
        this.uiManager = UIManager.s_instance;

        this.transform.position = this.playerData.myPlayer.playerPositon;

        this.serverboundRPCs.InstantiateCursorRpc();
    }

    public void SetCursor(PlaceTile cursor) {
        this.cursor = cursor;
    }

    void FixedUpdate() {
        if (!this.IsSpawned) return;
        if (!this.IsOwner) return;

        var verticalAxis = Input.GetAxis("Vertical") * Time.deltaTime * this.curMoveSpeed;
        var horizontalAxis = Input.GetAxis("Horizontal") * Time.deltaTime * this.curMoveSpeed;

        this.body.SetLinearVelocity(new Vector2(horizontalAxis, verticalAxis));
    }

    void LateUpdate() {
        if (!this.IsSpawned) return;
        if (!this.IsOwner) return;

        if (!UIManager.IsMouseOverUI()) {
            CursorAndCameraBehavior();
        }
        MiscBehavior();
    }

    void MiscBehavior() {
        if (Input.GetKeyDown(this.switchToBackground)) this.cursor.isBackground.Value = true;
        if (Input.GetKeyDown(this.switchToForeground)) this.cursor.isBackground.Value = false;

        if (Input.GetKeyDown(this.selectNextTile)) this.cursor.SelectNextTile();
        if (Input.GetKeyDown(this.selectPrevTile)) this.cursor.SelectPrevTile();


        if (Input.GetKeyDown(this.save)) {
            FindAnyObjectByType<SaveState>().RunSave();
        }
        if (Input.GetKeyDown(this.showInventory)) {
            this.uiManager.SetOrUnsetActiveUI(UIManager.UIType.Inventory);
        }
        if (Input.GetKeyDown(this.showTileSelection)) {
            this.uiManager.SetOrUnsetActiveUI(UIManager.UIType.TileSelection);
        }
        if (Input.GetKeyDown(KeyCode.Escape)) {
            this.uiManager.SetOrUnsetActiveUI(UIManager.UIType.None);
        }

    }

    void CursorAndCameraBehavior() {
        var scroll = Input.mouseScrollDelta;
        var sizeDifference = scroll.y * this.zoomSpeed;

        if (this.canEditWorldNow) {
            if (Input.GetKey(this.placeTile)) {
                this.cursor.PutTile();
            }
            if (Input.GetKey(this.eraseTile)) this.cursor.EraseTile();
            if (Input.GetKey(this.pickTile)) this.cursor.PickTile();
        }

        var prevSize = this.camera.Lens.OrthographicSize;
        var newSize = Math.Clamp(prevSize - sizeDifference, this.minCameraSize, this.maxCameraSize);
        this.camera.Lens.OrthographicSize = newSize;
    }

    void AllowEditingWorld() { this.canEditWorldNow = true; }

}
