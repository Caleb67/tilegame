using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using static System.Linq.Enumerable;

public abstract class Structure : ScriptableObject {
    [Range(0, 1f)]
    [SerializeField] float lowerThreshold;
    [Min(0f)]
    [SerializeField] float spreadScale = 100f;
    [Space(10)]
    [SerializeField] bool requiresVariant;
    [SerializeField] uint requiredVariant;


    public abstract Chunk Get(Vector2Int chunkPos);

    protected abstract Position rootPosition { get; }
    protected abstract Chunk FromPosition(Position position);


    protected (Position, Chunk) FromRoot(Vector2Int centerPos) {
        var noise = Noise.Scattered2D(
            centerPos,
            this.lowerThreshold * this.spreadScale
        );
        var isValid = noise > Mathf.Epsilon;
        if (!isValid) return (Position.NONE, null);

        var terrain = ServerTerrainGenerator.s_instance;
        var variant = terrain.GetVariant(centerPos);
        if (this.requiresVariant && variant != this.requiredVariant) {
            return (Position.NONE, null);
        }

        var chunk = FromPosition(this.rootPosition);
        chunk.position = centerPos;
        return (this.rootPosition, chunk);
    }

    protected abstract Position MeRelativeRoot(Vector2Int rootLocal);
    protected static List<Vector2Int> s_adjacent = (
            from x in Range(-1, 3)
            from y in Range(-1, 3)
            select new Vector2Int(x, y)
        ).ToList();
}