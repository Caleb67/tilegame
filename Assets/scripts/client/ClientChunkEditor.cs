
using UnityEngine;

public class ClientChunkEditor : IChunkEditor {
    public ClientChunkEditor(ServerboundRPCs serverboundRPCs) {
        this.serverboundRPCs = serverboundRPCs;
    }

    public (bool success, byte tile) GetTile(Vector2Int tilePos, bool isBackground) {
        var (chunkPos, posInChunk) = ClientChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunk) = ClientChunkManager.s_instance.GetChunk(chunkPos);
        if (!success) return (false, default);

        var tile = chunk.GetTile(new(posInChunk), isBackground);
        return (true, tile);
    }

    public (bool success, TileLocation) GetTileLocation(Vector2Int tilePos, bool isBackground) {
        var (chunkPos, posInChunk) = ClientChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunk) = ClientChunkManager.s_instance.GetChunk(chunkPos);
        if (!success) return (false, default);

        var location = new TileLocation(chunk, new(posInChunk), tilePos, isBackground);
        return (true, location);
    }

    public bool PutTile(Vector2Int tilePos, byte tileId, bool isBackground, bool updateNeighbours = false, bool shouldBroadcast = true) {
        var (chunkPos, posInChunk) = ClientChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunkRenderer) = ClientChunkManager.s_instance.GetChunkRenderer(chunkPos);
        if (!success) return false;

        var location = new TileLocation(chunkRenderer.chunk, new(posInChunk), tilePos, isBackground);
        chunkRenderer.chunk.PutTile(location, tileId, isBackground, updateNeighbours);

        chunkRenderer.MarkDirty();

        if (shouldBroadcast) {
            this.serverboundRPCs.PutTileRpc(tilePos, tileId, isBackground);
        }
        return true;
    }

    public bool EraseTile(Vector2Int tilePos, bool isBackground, bool updateNeighbours = false) {
        var emptyId = isBackground
            ? TileManager.s_instance.backgroundEmptyID
            : TileManager.s_instance.foregroundEmptyID;

        var success = PutTile(tilePos, emptyId, isBackground, updateNeighbours, shouldBroadcast: false);
        this.serverboundRPCs.EraseTileRpc(tilePos, isBackground);
        return success;
    }

    ServerboundRPCs serverboundRPCs;
}