
using UnityEngine;

public class ServerChunkEditor : IChunkEditor {
    public (bool success, byte tile) GetTile(Vector2Int tilePos, bool isBackground) {
        var (chunkPos, posInChunk) = ServerChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunk) = ServerChunkManager.s_instance.GetChunk(chunkPos);
        if (!success) return (false, default);

        var tile = chunk.GetTile(new(posInChunk), isBackground);
        return (true, tile);
    }

    public (bool success, TileLocation) GetTileLocation(Vector2Int tilePos, bool isBackground) {
        var (chunkPos, posInChunk) = ServerChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunk) = ServerChunkManager.s_instance.GetChunk(chunkPos);
        if (!success) return (false, default);

        var location = new TileLocation(chunk, new(posInChunk), tilePos, isBackground);
        return (true, location);
    }

    public bool PutTile(Vector2Int tilePos, byte tileId, bool isBackground, bool updateNeighbours = false, bool shouldBroadcast = true) {
        var (chunkPos, posInChunk) = ServerChunkManager.s_instance.CalculateChunkPos(tilePos);
        var (success, chunk) = ServerChunkManager.s_instance.GetChunk(chunkPos);
        if (!success) return false;

        var location = new TileLocation(chunk, new(posInChunk), tilePos, isBackground);
        chunk.PutTile(location, tileId, isBackground, updateNeighbours);

        if (shouldBroadcast) {
            GameData.s_allClientBoundRPCs.ChangeChunkRpc(chunk);
        }
        return true;
    }

    public bool EraseTile(Vector2Int tilePos, bool isBackground, bool updateNeighbours = false) {
        var emptyId = isBackground
            ? TileManager.s_instance.backgroundEmptyID
            : TileManager.s_instance.foregroundEmptyID;

        return PutTile(tilePos, emptyId, isBackground, updateNeighbours);
    }

}