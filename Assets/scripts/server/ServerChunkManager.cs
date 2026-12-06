
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using static System.Linq.Enumerable;

public class ServerChunkManager : ChunkManager2 {
    public List<PlayerChunkLoader> players = new();

    static ServerChunkManager _s_instance;
    public static ServerChunkManager s_instance {
        get {
            if (_s_instance == null) {
                _s_instance = FindAnyObjectByType<ServerChunkManager>();
            }
            return _s_instance;
        }
    }

    public override IChunkEditor chunkEditor => new ServerChunkEditor();

    List<Chunk> loadedChunks = new();

    LevelData.LevelChunkData levelChunkData;

    public override IEnumerable<Chunk> GetLoadedChunks() {
        return this.loadedChunks.AsReadOnly();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        this.chunkLoadBufferRadius = this.chunkLoadRadius + 1;
        this.levelChunkData = LevelData.LoadChunksFromFileSync(
            this.playerData.saveName
        );
    }

    protected override void Tick() {
        foreach (var player in this.players) {
            if (!player.IsSpawned) continue;

            MarkCleanAroundPlayer(player);
            LoadNewAroundPlayer(player);
        }
    }

    void MarkCleanAroundPlayer(PlayerChunkLoader player) {
        var playerChunkPos = player.position.chunkPos.Value;
        foreach (var chunk in this.loadedChunks) {
            if (WasAlreadyChecked(chunk)) continue;

            if (IsInLoadRange(chunk.position, playerChunkPos)) {
                chunk.canPerformBehaviours = true;
            }
            if (IsInBufferRange(chunk.position, playerChunkPos)) {
                chunk.isDirty = false;
            }

            if (chunk.isModified) {
                chunk.isModified = false;
                GameData.s_allClientBoundRPCs.ChangeChunkRpc(chunk);
            }
        }
    }

    void LoadNewAroundPlayer(PlayerChunkLoader player) {
        var playerChunkPos = player.position.chunkPos.Value;
        var range = MakeBufferRange(playerChunkPos);

        foreach (var pos in range) {

            var containsPos = this.loadedChunks.Any(chunk => chunk.position == pos);

            if (containsPos) continue;
            else LoadOrGenerate(pos);
        }

    }

    protected override void LoadPosition(Vector2Int pos) { }

    protected override void UnloadChunk(Chunk chunk, Vector2Int chunkPos) {
        if (chunk.MustSave()) {
            WriteToFileBuffer(chunk, chunk.position);
        }
        this.loadedChunks.RemoveSwapBack(chunk);
    }

    public Chunk LoadOrGenerate(Vector2Int chunkPos) {
        var chunk = LoadFromFileBuffer(chunkPos);

        if (chunk == null) {
            chunk = ServerTerrainGenerator.s_instance.Generate(chunkPos);
        }
        chunk.isDirty = false;
        this.loadedChunks.Add(chunk);
        return chunk;
    }

    Chunk LoadFromFileBuffer(Vector2Int chunkPos) {
        var savedChunks = this.levelChunkData.chunks;
        var chunk = savedChunks.FirstOrDefault(it => it.position == chunkPos);
        chunk?.MarkRequiresSave();
        return chunk;
    }

    void WriteToFileBuffer(Chunk chunk, Vector2Int chunkPos) {
        if (this.levelChunkData.chunks == null) this.levelChunkData.chunks = new();

        this.levelChunkData.chunks.RemoveAll(
            savedChunk => savedChunk.position == chunkPos
        );
        this.levelChunkData.chunks.Add(chunk);

    }

    public override void SaveAll() {
        foreach (var chunk in this.loadedChunks) {
            UnloadChunk(chunk, chunk.position);
        }

        LevelData.SaveChunksSync(this.playerData.saveName, this.levelChunkData);
    }
}
