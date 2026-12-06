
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
            Debug.LogWarning("client chunks inconsistent with server? that chunk doesn't exist on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
        }



        byte originalTile;
        (success, originalTile) = chunkManager.chunkEditor.GetTile(
            tilePosition, isBackground
        );

        var testInventory = playerInventory.Clone();
        success = PlaceTileVerifier.CanObtainResourcesFromTile(
            testInventory, originalTile
        );
        if (!success) {
            Debug.LogWarning("client inventory inconsistent with server? no room in inventory on server!");
            return;
        }

        success = PlaceTileVerifier.CanSpendResourcesForTile(testInventory, tileId);
        if (!success) {
            Debug.LogWarning("client inventory inconsistent with server? not enough resources in inventory on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
            return;
        }

        var onlyInBackground = GlobalTileInfo.s_instance.backgroundExclusiveTiles;
        var onlyInForeground = GlobalTileInfo.s_instance.foregroundExclusiveTiles;
        if (onlyInForeground.Contains(tileId) && isBackground) {
            Debug.LogWarning("client data inconsistent with server? cant place that in background on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
            return;
        }
        if (onlyInBackground.Contains(tileId) && !isBackground) {
            Debug.LogWarning("client data inconsistent with server? cant place that in foreground on server!");
            this.clientboundRPCs.SendPutTileFailRpc(invMetadata, invContents);
            return;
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