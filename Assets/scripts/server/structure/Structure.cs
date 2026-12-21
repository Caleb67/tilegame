
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using static System.Linq.Enumerable;

[CreateAssetMenu(
    fileName = "New Structure",
    menuName = "Structures/Structure"
)]
public class Structure : ScriptableObject {
    public ChunkGameObject[] chunks = new ChunkGameObject[9];

    [Range(0, 1f)]
    [SerializeField] float lowerThreshold;

    [SerializeField] bool requiresVariant;
    [SerializeField] uint requiredVariant;

    public Chunk Get(Vector2Int chunkPos) {
        var (position, center) = FromCenter(chunkPos);
        if (position is not Position.NONE) return center;

        foreach (var adjLocal in s_adjacent) {
            var adjacent = chunkPos + adjLocal;

            var (adjPos, _) = FromCenter(adjacent);
            if (adjPos is Position.NONE) continue;

            var chunk = FromPosition(
                MeRelativeCenter(adjLocal)
            );
            chunk.position = chunkPos;
            return chunk;
        }
        return null;
    }


    const float SPREAD_SCALE = 1000F;
    (Position, Chunk) FromCenter(Vector2Int centerPos) {
        var noise = Noise.Scattered2D(
            centerPos,
            this.lowerThreshold * SPREAD_SCALE
        );
        var isValid = noise >= this.lowerThreshold;
        if (!isValid) return (Position.NONE, null);

        var terrain = ServerTerrainGenerator.s_instance;
        var variant = terrain.GetVariant(centerPos);
        if (this.requiresVariant && variant != this.requiredVariant) {
            return (Position.NONE, null);
        }

        var chunk = FromPosition(Position.MIDDLE_CENTER);
        chunk.position = centerPos;
        return (Position.MIDDLE_CENTER, chunk);
    }
    Chunk FromPosition(Position position) {
        if (position == Position.NONE) return null;

        var chunk = this.chunks[(int)(position - 1)];
        return chunk.chunk.Clone();
    }
    Position MeRelativeCenter(Vector2Int centerLocal) {
        return centerLocal switch {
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
    static List<Vector2Int> s_adjacent = (
            from x in Range(-1, 3)
            from y in Range(-1, 3)
            select new Vector2Int(x, y)
        ).ToList();
}