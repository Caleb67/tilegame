
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using static System.Linq.Enumerable;

[CreateAssetMenu(
    fileName = "New Structure (3x3)",
    menuName = "Structures/Structure (3x3)"
)]
public class Structure3x3 : Structure {
    [Space(10)]
    public ChunkGameObject[] chunks = new ChunkGameObject[9];
    protected override Position rootPosition => Position.MIDDLE_CENTER;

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

        var chunk = this.chunks[(int)(position - 1)];
        return chunk.chunk.Clone();
    }

    protected override Position MeRelativeRoot(Vector2Int rootLocal) {
        return rootLocal switch {
            { x: 0, y: 1 } => Position.BOTTOM_CENTER,
            { x: 0, y: 0 } => Position.MIDDLE_CENTER,
            { x: 0, y: -1 } => Position.TOP_CENTER,

            { x: -1, y: 1 } => Position.BOTTOM_RIGHT,
            { x: -1, y: 0 } => Position.MIDDLE_RIGHT,
            { x: -1, y: -1 } => Position.TOP_RIGHT,

            { x: 1, y: 1 } => Position.BOTTOM_LEFT,
            { x: 1, y: 0 } => Position.MIDDLE_LEFT,
            { x: 1, y: -1 } => Position.TOP_LEFT,

            _ => Position.NONE,
        };
    }
}