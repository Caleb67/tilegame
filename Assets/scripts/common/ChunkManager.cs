using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static System.Linq.Enumerable;

public abstract class ChunkManager2 : MonoBehaviour {
    [field: Space(10)]
    [field: Header("Chunk")]
    [field: SerializeField] public Grid chunkGrid { get; private set; }

    [SerializeField] protected int chunkLoadRadius;

    [Header("Data")]
    [SerializeField] protected PlayerData playerData;

    public abstract IEnumerable<Chunk> GetLoadedChunks();

    public abstract IChunkEditor chunkEditor { get; }

    protected int chunkLoadBufferRadius;

    protected bool shouldSave = false;

    public Chunk[] GetChunksBufferAround(Vector2Int chunkPos) {
        var chunks = GetLoadedChunks()
            .Where(
                chunk => IsInBufferRange(
                    chunk.position, chunkPos
                )
            );

        var result = chunks.ToArray();

        return result;
    }

    public Chunk[] GetChunksLoadAround(Vector2Int chunkPos) {
        var chunks = GetLoadedChunks()
            .Where(
                chunk => IsInLoadRange(
                    chunk.position, chunkPos
                )
            );

        var result = chunks.ToArray();

        return result;
    }

    public (bool success, Chunk chunk) GetChunk(Vector2Int chunkPos) {
        var result = GetLoadedChunks().FirstOrDefault(it => it.position == chunkPos);
        if (result == null) { return (false, null); }
        else return (true, result);
    }

    public void SetShouldSave() {
        this.shouldSave = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        this.chunkLoadBufferRadius = this.chunkLoadRadius + 1;
    }

    protected virtual void LoadPosition(Vector2Int pos) { }
    protected abstract void UnloadChunk(Chunk chunk, Vector2Int chunkPos);

    protected virtual void Tick() { }

    public virtual void SaveAll() { }

    public void BaseTick() {
        foreach (var chunk in GetLoadedChunks()) {
            chunk.isDirty = true;
            //chunk.canPerformBehaviours = false;
        }

        Tick();

        if (this.shouldSave) {
            this.shouldSave = false;
            SaveAll();
        }

        var toRemove = GetLoadedChunks()
                .Where(entry => entry.isDirty)
                .ToArray();

        foreach (var entry in toRemove) {
            UnloadChunk(entry, entry.position);
        }
    }

    void LateUpdate() {
        BaseTick();
    }

    protected bool IsInLoadRange(Vector2Int chunkPos, Vector2Int loadCenterPos) {
        return
            Math.Abs(chunkPos.x - loadCenterPos.x) <= this.chunkLoadRadius
            &&
            Math.Abs(chunkPos.y - loadCenterPos.y) <= this.chunkLoadRadius;
    }
    protected bool IsInBufferRange(Vector2Int chunkPos, Vector2Int loadCenterPos) {
        return
            Math.Abs(chunkPos.x - loadCenterPos.x) <= this.chunkLoadBufferRadius
            &&
            Math.Abs(chunkPos.y - loadCenterPos.y) <= this.chunkLoadBufferRadius;
    }

    protected int LoadRangeWidth => this.chunkLoadRadius * 2 + 1;
    protected int BufferRangeWidth => this.chunkLoadRadius * 2 + 1;

    protected IEnumerable<Vector2Int> MakeLoadRange(Vector2Int chunkPos) {
        var bottomLeft = new Vector3Int(
            chunkPos.x - this.chunkLoadRadius,
            chunkPos.y - this.chunkLoadRadius
        );
        var all = from x in Range(bottomLeft.x, this.LoadRangeWidth)
                  from y in Range(bottomLeft.y, this.LoadRangeWidth)
                  select new Vector2Int(x, y);
        return all;
    }

    protected IEnumerable<Vector2Int> MakeBufferRange(Vector2Int chunkPos) {
        var bottomLeft = new Vector3Int(
            chunkPos.x - this.chunkLoadRadius,
            chunkPos.y - this.chunkLoadRadius
        );
        var all = from x in Range(bottomLeft.x, this.BufferRangeWidth)
                  from y in Range(bottomLeft.y, this.BufferRangeWidth)
                  select new Vector2Int(x, y);
        return all;
    }

    protected static bool WasAlreadyChecked(Chunk chunk) {
        return chunk.isDirty == false;
    }

    public (Vector2Int result, Vector2Int posInChunk) CalculateChunkPos(Vector2Int worldTilePos) {
        var remainder = new Vector2Int(
            ((worldTilePos.x % Chunk.CHUNK_SIZE) + Chunk.CHUNK_SIZE) % Chunk.CHUNK_SIZE,
            ((worldTilePos.y % Chunk.CHUNK_SIZE) + Chunk.CHUNK_SIZE) % Chunk.CHUNK_SIZE
        );
        var result = new Vector2Int(
            (int)Mathf.Floor(worldTilePos.x / (float)Chunk.CHUNK_SIZE),
            (int)Mathf.Floor(worldTilePos.y / (float)Chunk.CHUNK_SIZE)
        );

        var posInChunk = new Vector2Int(
            remainder.x >= 0 ? remainder.x : Chunk.CHUNK_SIZE - remainder.x,
            remainder.y >= 0 ? remainder.y : Chunk.CHUNK_SIZE - remainder.y
        );

        return (result, posInChunk);
    }
}