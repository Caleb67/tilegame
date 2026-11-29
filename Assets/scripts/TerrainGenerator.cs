using System.Collections.Generic;
using System.Linq;
using static System.Linq.Enumerable;
using UnityEngine;
using System;
using Unity.Mathematics;
using Unity.VisualScripting;

public class TerrainGenerator : MonoBehaviour
{

    
    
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

    [Header("Chunk")]
    [SerializeField] Grid chunkManager;
    [SerializeField] int chunkLoadRadius;
    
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
                if (variance > entry.lowerThreshold) {
                    return entry.chunkPrefab;
                }
            }
            return null;
        }
    }

    [Header("Variants")]

    [SerializeField] List<Variant> variants = new();
    [SerializeField] ChunkGameObject defaultChunkPrefab;

    [Header("Data")]
    [SerializeField] PlayerData playerData;

    Dictionary<Vector3Int, ChunkGameObject> loadedChunks = new();

    float offsetX;
    float offsetY;

    float varianceOffsetX;
    float varianceOffsetY;

    int seed;

    int chunkLoadBufferRadius;

    bool shouldSave = false;
    public void SetShouldSave() {
        this.shouldSave = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        this.seed = this.playerData.saveSeed;
        System.Random random = new(this.seed);
        this.offsetX = (float) random.NextDouble() * 10_000f;
        this.offsetY = (float) random.NextDouble() * 10_000f;
        this.varianceOffsetX = (float) random.NextDouble() * 10_000f;
        this.varianceOffsetY = (float) random.NextDouble() * 10_000f;
        this.chunkLoadBufferRadius = this.chunkLoadRadius + 1;
    }

    
    void LateUpdate() {
        // because it needs to always happen after chunks mark themselves dirty
        Tick();
    }

    void LoadPosition(Vector3Int pos){
        if (!this.loadedChunks.ContainsKey(pos)) {
            this.loadedChunks[pos] = LoadOrGenerate(pos);
        }
        if (this.loadedChunks[pos].IsModified() && this.shouldSave) {
            WriteToFile(this.loadedChunks[pos], pos);
        }
        this.loadedChunks[pos].MarkClean();
    }

    public void Tick() {
        var curChunkPos = this.chunkManager.WorldToCell(this.transform.position);
        var positionsToLoad = GetPositionsToLoad(curChunkPos);
        var positionsToBuffer = GetPositionsToBuffer(curChunkPos)
                .Except(positionsToLoad);
        foreach (var pos in positionsToLoad) {
            LoadPosition(pos);
            this.loadedChunks[pos].canPerformBehaviours = true;
        }
        foreach (var pos in positionsToBuffer) {
            LoadPosition(pos);
            this.loadedChunks[pos].canPerformBehaviours = false;
        }
        this.shouldSave = false;
    }

    void Update() {
        var toRemove = this.loadedChunks.Where(
                        entry => entry.Value.IsDirty()
                    ).ToList();

        foreach (var entry in toRemove) {
            if (entry.Value.IsModified()) {
                WriteToFile(entry.Value, entry.Key);
            }
            Destroy(entry.Value.gameObject);
            this.loadedChunks.Remove(entry.Key);
            
        }
    }

    Vector3Int[] GetPositionsToLoad(Vector3Int center) {
        
        var bottomLeft = new Vector3Int(
            center.x - this.chunkLoadRadius,
            center.y - this.chunkLoadRadius
        );
        var topRight = new Vector3Int(
            center.x + this.chunkLoadRadius,
            center.y + this.chunkLoadRadius
        );
        
        var all = from x in Range(bottomLeft.x, topRight.x - bottomLeft.x)
                from y in Range(bottomLeft.y, topRight.y - bottomLeft.y)
                select new Vector3Int(x, y);
        return all.ToArray();
    }

    Vector3Int[] GetPositionsToBuffer(Vector3Int center)
    {
        var bottomLeft = new Vector3Int(
            center.x - this.chunkLoadBufferRadius,
            center.y - this.chunkLoadBufferRadius
        );
        var topRight = new Vector3Int(
            center.x + this.chunkLoadBufferRadius,
            center.y + this.chunkLoadBufferRadius
        );
        
        var all = from x in Range(bottomLeft.x, topRight.x - bottomLeft.x)
                from y in Range(bottomLeft.y, topRight.y - bottomLeft.y)
                select new Vector3Int(x, y);
        return all.ToArray();
    }

    ChunkGameObject LoadOrGenerate(Vector3Int chunkPos) {
        var chunk = LoadFromFile(chunkPos);
        if (chunk == null) {
            chunk = Generate(chunkPos);
        }
        return chunk;
    }

    ChunkGameObject Generate(Vector3Int chunkPos) {
        float x = chunkPos.x + 0.001f;
        float y = chunkPos.y + 0.001f;
        /* float rand = Mathf.PerlinNoise(
            (x * this.scaleX) + this.offsetX, 
            (y * this.scaleY) + this.offsetY
        ); */       

        float variance = Mathf.PerlinNoise(
            (x * this.scaleX) + this.varianceOffsetX, 
            (y * this.scaleY) + this.varianceOffsetY
        );

        var rand = Noise.Average(
            x, y,
            this.offsetX, this.offsetY,
            this.noiseLayers
        );

        ChunkGameObject chunk = null;
        foreach (var variant in this.variants) {
            if (rand > variant.lowerThreshold) {
                chunk = variant.Choose(variance);
                break;
            }
        }
        if (chunk == null) chunk = this.defaultChunkPrefab;

        var realPos = this.chunkManager.CellToWorld(chunkPos);

        chunk = Instantiate(chunk, realPos, Quaternion.identity, this.chunkManager.transform);
        chunk.chunk.position = (Vector2Int)chunkPos;
        return chunk;
    }

    ChunkGameObject LoadFromFile(Vector3Int chunkPos) {
        var data = LevelData.LoadFromFile(this.playerData.savePath);

        ChunkGameObject chunkOut = null;
        
        foreach (var chunk in data.chunks) {
            var pos = (Vector3Int)chunk.position;
            if (pos != chunkPos) continue;

            var realPos = this.chunkManager.CellToWorld(chunkPos);
            
            chunkOut = Instantiate(this.defaultChunkPrefab, realPos, Quaternion.identity, this.chunkManager.transform);
            chunkOut.chunk = chunk;
        }

        return chunkOut;
    }
    
    void WriteToFile(ChunkGameObject chunk, Vector3Int chunkPos) {
        var data = LevelData.LoadFromFile(this.playerData.savePath);
        if (data == null) data = new LevelData();

        data.chunks.RemoveAll(
            savedChunk => (Vector3Int)savedChunk.position == chunkPos
        );
        data.chunks.Add(chunk.chunk);

        LevelData.Save(this.playerData.savePath, data);
    }
}
