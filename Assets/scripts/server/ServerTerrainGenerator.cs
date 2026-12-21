using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using static System.Linq.Enumerable;

public class ServerTerrainGenerator : MonoBehaviour {
    static ServerTerrainGenerator _s_instance;
    public static ServerTerrainGenerator s_instance {
        get {
            if (_s_instance == null) {
                _s_instance = FindAnyObjectByType<ServerTerrainGenerator>();
            }
            return _s_instance;
        }
    }


    [Serializable]
    public struct Noise {
        [Serializable]
        public enum Type {
            PERLIN = 0, WORLEY = 1
        }

        public Type type;

        [Space(10)]
        public float scaleX;
        public float scaleY;

        [Space(5)]
        [Range(0f, 1f)]
        public float weight;

        public float Get(float x, float y, float offsetX, float offsetY) {
            return this.type switch {
                Type.PERLIN => Mathf.PerlinNoise(
                    (x * this.scaleX) + offsetX,
                    (y * this.scaleX) + offsetY
                ),
                Type.WORLEY => noise.cellular(
                    new float2(
                        x * this.scaleX + offsetX,
                        y * this.scaleX + offsetY
                    )
                ).x,
                _ => throw new NotImplementedException()
            };
        }

        public static float Average(
            float x, float y, float offsetX, float offsetY,
            IEnumerable<Noise> noiseLayers
        ) {
            var total = noiseLayers.Sum(it => it.weight * it.Get(x, y, offsetX, offsetY));
            var weightTotal = noiseLayers.Sum(it => it.weight);
            return total / weightTotal;
        }
    }

    [Header("Noise")]
    [SerializeField] List<Noise> noiseLayers = new();

    [Space(10)]
    [SerializeField] float scaleX;
    [SerializeField] float scaleY;

    [Serializable]
    public struct Variant {
        [Range(0.0f, 1.0f)]
        public float lowerThreshold;

        [Serializable]
        public struct ChunkEntry {
            [Range(0.0f, 1.0f)]
            public float lowerThreshold;
            public ChunkGameObject chunkPrefab;
        }

        public List<ChunkEntry> entries;

        public ChunkGameObject Choose(float variance) {
            foreach (var entry in this.entries) {
                if (variance >= entry.lowerThreshold) {
                    return entry.chunkPrefab;
                }
            }
            return this.entries
                .LastOrDefault()
                .chunkPrefab;
        }
    }

    [Header("Variants")]

    [SerializeField] List<Variant> variants = new();

    [field: SerializeField]
    public ChunkGameObject defaultChunkPrefab { get; private set; }

    [Header("Data")]
    [SerializeField] PlayerData playerData;

    float offsetX;
    float offsetY;

    float varianceOffsetX;
    float varianceOffsetY;

    int seed;


    public (float noise, float variance) GetNoise(Vector2Int chunkPos) {
        float x = chunkPos.x + 0.001f;
        float y = chunkPos.y + 0.001f;

        var noise = Noise.Average(
            x, y,
            this.offsetX, this.offsetY,
            this.noiseLayers
        );
        float variance = Mathf.Clamp01(Mathf.PerlinNoise(
            (x * this.scaleX) + this.varianceOffsetX,
            (y * this.scaleY) + this.varianceOffsetY
        ));

        return (noise, variance);
    }

    public Chunk Generate(Vector2Int chunkPos) {
        var fixedStructure = Structures.s_instance.Get(chunkPos);
        if (fixedStructure is not null) return fixedStructure;

        var (noise, variance) = GetNoise(chunkPos);

        foreach (var variant in this.variants) {
            if (noise > variant.lowerThreshold) {
                var chunk = variant.Choose(variance).chunk.Clone();
                chunk.position = chunkPos;
                return chunk;
            }
        }

        Debug.Log($"noise value {noise} has no variant");

        return this.defaultChunkPrefab.chunk;
    }

    public uint GetVariant(Vector2Int chunkPos) {
        var (noise, _) = GetNoise(chunkPos);
        var withIdxs = this.variants
            .Select((it, idx) => (it, idx));

        foreach (var (variant, idx) in withIdxs) {
            if (noise > variant.lowerThreshold) return (uint)idx;
        }

        Debug.Log($"noise value {noise} has no variant");
        return 0;
    }

    void Start() {
        this.seed = this.playerData.saveSeed;
        System.Random random = new(this.seed);
        this.offsetX = (float)random.NextDouble() * 10_000f;
        this.offsetY = (float)random.NextDouble() * 10_000f;
        this.varianceOffsetX = (float)random.NextDouble() * 10_000f;
        this.varianceOffsetY = (float)random.NextDouble() * 10_000f;
    }
}
