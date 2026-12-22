
using System;
using Unity.Netcode;
using UnityEngine;

public class ServerboundRPCs : NetworkBehaviour {
    [SerializeField] ClientboundRPCs clientboundRPCs;
    AllClientBoundRPCs allClientBoundRPCs;

    [Space(10)]
    [Header("Network Prefabs")]
    [SerializeField] PlaceTile cursorPrefab;

    public override void OnNetworkSpawn() {
        if (this.IsOwner) OnClientsideNetworkSpawn();
        this.allClientBoundRPCs = FindAnyObjectByType<AllClientBoundRPCs>();
        base.OnNetworkSpawn();
    }

    void OnClientsideNetworkSpawn() {
        ClientChunkManager.s_instance.serverboundRPCs = this;
        GameData.s_serverboundRPCs = this;
    }

    [Rpc(SendTo.Authority)]
    public void InstantiateCursorRpc() {
        var cursor = Instantiate(this.cursorPrefab, this.transform);
        var cursorNetworkObject = cursor.GetComponent<NetworkObject>();
        cursorNetworkObject.SpawnWithOwnership(this.OwnerClientId);
        cursorNetworkObject.TrySetParent(this.NetworkObject);
    }

    [Rpc(SendTo.Authority)]
    public void RequestChunkRpc(Vector2Int chunkPosition) {
        var chunkManager = ServerChunkManager.s_instance;

        var (success, chunk) = chunkManager.GetChunk(chunkPosition);

        if (!success) return;
        else this.clientboundRPCs.SendChunkDataRpc(chunk);
    }

    const string CHUNK_WARNING = "client chunks inconsistent with server? that chunk doesn't exist on server!";
    const string BACKGROUND_WARNING = "client data inconsistent with server? cant place that in background on server!";
    const string FOREGROUND_WARNING = "client data inconsistent with server? cant place that in foreground on server!";
    String GetInvWarning(InvResult result) => result switch {
        InvResult.NO_ITEMS
            => "client inventory inconsistent with server? missing needed resources in inventory on server!",
        InvResult.NO_ESSENCE
            => "client inventory inconsistent with server? missing essence in inventory on server!",
        InvResult.NO_SPACE
            => "client inventory inconsistent with server? not enough space in inventory on server!",
        InvResult.SUCCESS
            => "why did we log an error on success?",

        _ => throw new NotImplementedException("hey fix this")
    };

    [Rpc(SendTo.Authority)]
    public void PutTileRpc(Vector2Int tilePosition, byte tileId, bool isBackground) {
        Debug.Log("put a tile");
        var chunkManager = ServerChunkManager.s_instance;

        var clientId = this.OwnerClientId;
        var playerInfo = ServerPlayersManager.s_instance.players[clientId];
        var playerInventory = playerInfo.inventory;

        var (invMetadata, invContents) = playerInventory.AsNetworkSerializable();

        var (chunkPos, _) = chunkManager.CalculateChunkPos(tilePosition);
        var (success, chunk) = chunkManager.GetChunk(chunkPos);
        if (!success) {
            Debug.LogWarning(CHUNK_WARNING);
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
        }

        byte originalTile;
        (success, originalTile) = chunkManager.chunkEditor.GetTile(
            tilePosition, isBackground
        );

        var testInventory = playerInventory.Clone();
        var result = PlaceTileVerifier.CanObtainResourcesFromTile(
            testInventory, originalTile
        );
        if (result is not InvResult.SUCCESS) {
            Debug.LogWarning(GetInvWarning(result));
            return;
        }

        result = PlaceTileVerifier.CanSpendResourcesForTile(testInventory, tileId);
        if (result is not InvResult.SUCCESS) {
            Debug.LogWarning(GetInvWarning(result));
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
            return;
        }

        var TILE_MANAGER = TileManager.s_instance;
        var newTileEntry = TILE_MANAGER.entries[tileId];

        var exclusivity = newTileEntry.exclusivity;

        switch (exclusivity, isBackground) {
            case (TileExclusivity.ForegroundOnly, true):
                Debug.LogWarning(BACKGROUND_WARNING);
                this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
                return;
            case (TileExclusivity.BackgroundOnly, false):
                Debug.LogWarning(FOREGROUND_WARNING);
                this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
                return;
            default: break;
        }

        success = chunkManager.chunkEditor.PutTile(
            tilePosition,
            tileId,
            isBackground,
            updateNeighbours: true
        );
        if (!success) {
            Debug.Log("client chunks inconsistent with server? placement failed on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
        }
        else this.allClientBoundRPCs.ChangeChunkRpc(chunk);

        playerInventory.ReplaceWith(testInventory);
    }

    [Rpc(SendTo.Authority)]
    public void EraseTileRpc(Vector2Int tilePosition, bool isBackground) {
        Debug.Log("put a tile");
        var chunkManager = ServerChunkManager.s_instance;

        var clientId = this.OwnerClientId;
        var playerInfo = ServerPlayersManager.s_instance.players[clientId];
        var playerInventory = playerInfo.inventory;

        var (invMetadata, invContents) = playerInventory.AsNetworkSerializable();

        var (chunkPos, _) = chunkManager.CalculateChunkPos(tilePosition);
        var (success, chunk) = chunkManager.GetChunk(chunkPos);
        if (!success) {
            Debug.LogWarning(CHUNK_WARNING);
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
        }

        byte originalTile;
        (_, originalTile) = chunkManager.chunkEditor.GetTile(
            tilePosition, isBackground
        );

        var testInventory = playerInventory.Clone();
        var result = PlaceTileVerifier.CanObtainResourcesFromTile(
            testInventory, originalTile
        );
        if (result is not InvResult.SUCCESS) {
            Debug.LogWarning(GetInvWarning(result));
            return;
        }

        success = chunkManager.chunkEditor.EraseTile(
            tilePosition,
            isBackground,
            updateNeighbours: true
        );
        if (!success) {
            Debug.Log("client chunks inconsistent with server? erase failed on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
        }
        else this.allClientBoundRPCs.ChangeChunkRpc(chunk);

        playerInventory.ReplaceWith(testInventory);
    }

    [Rpc(SendTo.Authority)]
    public void RequestInventoryRpc() {
        var clientId = this.OwnerClientId;
        var playerInfo = ServerPlayersManager.s_instance.players[clientId];
        var playerInventory = playerInfo.inventory;

        var (invMetadata, invContents) = playerInventory.AsNetworkSerializable();

        this.clientboundRPCs.SendInventoryDataRpc(invMetadata, invContents);
    }

    [Rpc(SendTo.Authority)]
    public void DisconnectPlayerRpc() {
        ServerPlayersManager.s_instance.DisconnectPlayer(
            this.OwnerClientId
        );
    }
}