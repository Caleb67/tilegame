
using System.Collections.Generic;
using UnityEngine;
using static System.Linq.Enumerable;

public interface IChunkEditor {
    (bool success, TileLocation) GetTileLocation(Vector2Int tilePos, bool isBackground);

    public bool TryGetTileLocations(Vector2Int worldTilePosTopLeft, int width, int height, bool isBackground, out TileLocation[] locations) {
        locations = default;

        var outLocations = new List<TileLocation>();
        var worldPositions =
                from x in Range(0, width)
                from y in Range(0, height)
                select new Vector2Int(x, y) + worldTilePosTopLeft;

        foreach (var pos in worldPositions) {
            var (success, location) = GetTileLocation(
                pos, isBackground
            );
            if (!success) return false;
            outLocations.Add(location);
        }

        locations = outLocations.ToArray();
        return true;
    }

    (bool success, byte tile) GetTile(Vector2Int tilePos, bool isBackground);
    bool PutTile(Vector2Int tilePos, byte tileId, bool isBackground, bool updateNeighbours = false, bool shouldBroadcast = true);

    bool EraseTile(Vector2Int tilePos, bool isBackground, bool updateNeighbours = false);
}