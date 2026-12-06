
using Unity.Netcode;

public class AllClientBoundRPCs : NetworkBehaviour {
    
    [Rpc(SendTo.ClientsAndHost)]
    public void ChangeChunkRpc(Chunk newChunk)
    {
        var (success, chunk) = ClientChunkManager.s_instance.GetChunk(newChunk.position);
        if (success && chunk == newChunk) {
            return;
        }
        ClientChunkManager.s_instance.LoadChunk(newChunk);
    }
}