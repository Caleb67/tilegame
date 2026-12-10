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

    [Header("Structures")]
    [DictionaryDisplay(keyLabel = "Chunk Position", valueLabel = "Structure")]

    [SerializeField] Dictionary<Vector2Int, ChunkGameObject> fixedStructures = new();

    [Header("Data")]
    [SerializeField] PlayerData playerData;

    float offsetX;
    float offsetY;

    float varianceOffsetX;
    float varianceOffsetY;

    int seed;

    public Chunk Generate(Vector2Int chunkPos) {
        float x = chunkPos.x + 0.001f;
        float y = chunkPos.y + 0.001f;

        float variance = Mathf.Clamp01(Mathf.PerlinNoise(
            (x * this.scaleX) + this.varianceOffsetX,
            (y * this.scaleY) + this.varianceOffsetY
        ));

        var rand = Noise.Average(
            x, y,
            this.offsetX, this.offsetY,
            this.noiseLayers
        );

        var fixedStructure = this.fixedStructures.GetValueOrDefault(chunkPos);
        if (fixedStructure != null) {
            var chunk = fixedStructure.chunk.Clone();
            chunk.position = chunkPos;
            return chunk;
        }

        foreach (var variant in this.variants) {
            if (rand > variant.lowerThreshold) {
                var chunk = variant.Choose(variance).chunk.Clone();
                chunk.position = chunkPos;
                return chunk;
            }
        }
        return this.defaultChunkPrefab.chunk;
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
