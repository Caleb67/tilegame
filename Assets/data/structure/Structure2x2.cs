
using System;
using UnityEngine;

public class Structure2x2 : Structure {
    [Space(10)]
    public ChunkGameObject[] chunks = new ChunkGameObject[4];
    protected override Position rootPosition => Position.TOP_LEFT;

    public override Chunk Get(Vector2Int chunkPos) {
        var (position, center) = FromRoot(chunkPos);
        if (position is not Position.NONE) return center;

        foreach (var adjLocal in s_adjacent) {
            var adjacent = chunkPos + adjLocal;

            var (adjPos, _) = FromRoot(adjacent);
            if (adjPos is Position.NONE) continue;

            var chunk = FromPosition(
                MeRelativeRoot(adjLocal)
            );
            chunk.position = chunkPos;
            return chunk;
        }
        return null;
    }

    protected override Chunk FromPosition(Position position) {
        if (position == Position.NONE) return null;
        var idx = position switch {
            Position.TOP_LEFT => 0,
            Position.TOP_RIGHT => 1,
            Position.BOTTOM_LEFT => 2,
            Position.BOTTOM_RIGHT => 3,
            _ => TGDebug.LogErrorAndReturn(
                $"position {position} is not valid for structure {this.name}.",
                0
            )
        };
        var chunk = this.chunks[idx];
        return chunk.chunk.Clone();
    }

    protected override Position MeRelativeRoot(Vector2Int rootLocal) {
        return rootLocal switch {
            { x: 0, y: 1 } => Position.BOTTOM_LEFT,
            { x: 0, y: 0 } => Position.TOP_LEFT,

            { x: -1, y: 1 } => Position.BOTTOM_RIGHT,
            { x: -1, y: 0 } => Position.TOP_RIGHT,

            _ => Position.NONE,
        };
    }
}