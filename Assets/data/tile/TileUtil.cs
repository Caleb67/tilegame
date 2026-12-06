
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TileUtil {
    public static (bool success, IEnumerable<TileLocation> locations) TryGetAllRelative(
        TileLocation location, Vector3Int[] relativePositions
    ) {
        ChunkManager2 chunkManager =
                GameData.isServer
                ? ServerChunkManager.s_instance
                : ClientChunkManager.s_instance;
        var editor = chunkManager.chunkEditor;
        var results = relativePositions
            .Select(pos => {
                var (success, relativeLocation) = editor.GetTileLocation(
                    location.tilePositionInWorld + (Vector2Int)pos,
                    location.isBackground
                );
                return new {
                    success,
                    relativeLocation
                };
            })
            .Where(locationInfo => locationInfo.success)
            .Select(locationInfo => locationInfo.relativeLocation);

        var success = results.Count() == relativePositions.Count();
        return (success, results);
    }

    public static bool AllNeighboursAre(TileLocation location, byte tileId) {
        var positions = new[]{
            Vector3Int.up, Vector3Int.down,
            Vector3Int.left, Vector3Int.right
        };

        var (success, neighbours) = TryGetAllRelative(location, positions);
        if (!success) return false;

        var results = neighbours.Where(
            neighbourLocation => neighbourLocation
                .TryResolve(out byte neighbourId) != false
                && neighbourId == tileId
        );

        return results.Count() == positions.Length;
    }

    public static bool AnyNeighboursAre(TileLocation location, byte tileId) {
        var positions = new[]{
            Vector3Int.up, Vector3Int.down,
            Vector3Int.left, Vector3Int.right
        };

        var (success, neighbours) = TryGetAllRelative(location, positions);

        var results = neighbours.Where(
            neighbourLocation => neighbourLocation
                .TryResolve(out byte neighbourId) != false
                && neighbourId == tileId
        );

        return results.Any();
    }

}