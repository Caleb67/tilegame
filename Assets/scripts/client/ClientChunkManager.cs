
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ClientChunkManager : ChunkManager2 {
    [SerializeField] ChunkRenderer chunkRendererPrefab;

    public ServerboundRPCs serverboundRPCs;
    public PlayerChunkLoader player;

    List<ChunkRenderer> loadedChunks = new();
    public override IEnumerable<Chunk> GetLoadedChunks() {
        return this.loadedChunks
            .Select(it => it.chunk)
            .AsReadOnlyCollection();
    }

    static ClientChunkManager _s_instance;
    public static ClientChunkManager s_instance {
        get {
            if (_s_instance == null) {
                _s_instance = FindAnyObjectByType<ClientChunkManager>();
            }
            return _s_instance;
        }
    }

    public override IChunkEditor chunkEditor => new ClientChunkEditor(this.serverboundRPCs);

    public void ForceRedraw(Vector2Int chunkPos) {
        var chunk = this.loadedChunks.Where(it => it.chunk.position == chunkPos);

    }
    public void LoadChunk(Chunk chunk) {
        var idx = this.loadedChunks.FindIndex(it => it.chunk.FastEquals(chunk));
        if (idx == -1) this.loadedChunks.Add(
            MakeNewChunkRenderer(chunk)
        );
        else UpdateExistingChunkRenderer(
            this.loadedChunks[idx],
            chunk
        );
    }
    protected override void Tick() {
        if (this.player == null) return;

        var playerChunkPos = this.player.position.chunkPos.Value;

        foreach (var chunkRenderer in this.loadedChunks) {
            var chunk = chunkRenderer.chunk;
            if (WasAlreadyChecked(chunk)) continue;

            if (IsInLoadRange(chunk.position, playerChunkPos)) {
                chunk.isDirty = false;
            }
        }

        TickRender();
    }

    public (bool success, ChunkRenderer chunkRenderer) GetChunkRenderer(Vector2Int chunkPos) {
        var result = this.loadedChunks.FirstOrDefault(it => it.chunk.position == chunkPos);
        if (result == null) { return (false, null); }
        else return (true, result);
    }

    public void ReloadAllChunks() {
        this.player.ClientFetchChunks(
            this.player.curChunkPos.Value,
            this.player.curChunkPos.Value
        );
    }

    public void LoadChunks(IEnumerable<Chunk> newChunks) {
        foreach (var chunk in newChunks) {
            LoadChunk(chunk);
        }
    }

    protected override void UnloadChunk(Chunk chunk, Vector2Int chunkPos) {
        var idx = this.loadedChunks.FindIndex(it => it.chunk.position == chunkPos);
        if (idx == -1) return;
        var chunkRenderer = this.loadedChunks[idx];
        Destroy(chunkRenderer.gameObject);
        this.loadedChunks.RemoveAtSwapBack(idx);
    }

    void TickRender() {
        foreach (var chunkRenderer in this.loadedChunks) {
            chunkRenderer.RenderUpdate();
        }
    }

    void UpdateExistingChunkRenderer(ChunkRenderer renderer, Chunk chunk) {
        if (renderer.chunk.Equals(chunk)) return;
        renderer.MarkDirty();
        renderer.chunk = chunk;
    }
    ChunkRenderer MakeNewChunkRenderer(Chunk chunk) {
        return ChunkRenderer.Create(
            this.chunkRendererPrefab,
            chunk
        );
    }
}