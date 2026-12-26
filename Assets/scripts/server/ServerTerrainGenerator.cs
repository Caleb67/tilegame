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

    [field: SerializeField]
    public ChunkGameObject defaultChunkPrefab { get; private set; }

    [Header("Data")]
    [SerializeField] PlayerData playerData;
    [SerializeField] TerrainManager terrainManager;

    uint seed;

    public Chunk Generate(Vector2Int chunkPos) {
        var variantId = GetVariant(chunkPos);
        var featureNoise = this.terrainManager.GetFeatureNoise(
            chunkPos, this.seed
        );

        var biome = BiomeManager.s_instance.GetBiome(
            chunkPos, variantId
        );

        var chunk = biome.GetChunk(featureNoise);

        chunk = chunk ?? this.defaultChunkPrefab.chunk.Clone();
        chunk.position = chunkPos;
        return chunk;

        /* var fixedStructure = Structures.s_instance.Get(chunkPos);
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

        return this.defaultChunkPrefab.chunk; */
    }

    public uint GetVariant(Vector2Int chunkPos) {
        var noise = this.terrainManager.GetNoise(
            chunkPos, this.seed
        );
        var (_, idx) = this.terrainManager.GetVariantFromValue(
            noise
        );
        return idx;
    }

    void Start() {
        this.seed = this.playerData.saveSeed;
    }
}
