
using Unity.Netcode;
using UnityEngine;

public class ClientboundRPCs : NetworkBehaviour {
    [SerializeField] ServerboundRPCs serverboundRPCS;


    [Rpc(SendTo.Owner)]
    public void SendChunkDataRpc(Chunk chunk) {
        var chunkManager = ClientChunkManager.s_instance;
        chunkManager.LoadChunk(chunk);
    }

    [Rpc(SendTo.Owner)]
    public void SendInventoryDataRpc(NetworkInventoryData metadata, Item[] contents) {
        var newInventory = Inventory.FromNetworkSerializable(metadata, contents);
        PlayerData.s_instance.inventory.ReplaceWith(newInventory);
    }

    [Rpc(SendTo.Owner)]
    public void SendPutTileFailRpc(NetworkInventoryData metadata, Item[] contents) {
        var chunkManager = ClientChunkManager.s_instance;
        chunkManager.ReloadAllChunks();

        var restoreInventory = Inventory.FromNetworkSerializable(metadata, contents);
        PlayerData.s_instance.inventory.ReplaceWith(restoreInventory);
    }
}