
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

    ServerChunkIO chunkIO;

    public override IEnumerable<Chunk> GetLoadedChunks() {
        return this.loadedChunks.AsReadOnly();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        this.chunkLoadBufferRadius = this.chunkLoadRadius + 1;

        this.chunkIO = new(
            this.playerData.saveName
        );
    }

    protected override void Tick() {
        foreach (var player in this.players) {
            if (!player.IsSpawned) continue;

            MarkCleanAroundPlayer(player);
            LoadNewAroundPlayer(player);
        }
        var needsSave = this.loadedChunks
            .Where(it => it.isModified);

        this.chunkIO.AddChunksToSave(needsSave);

        this.chunkIO.Tick();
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
            else TryLoadOrGenerate(pos);
        }

    }

    protected override void LoadPosition(Vector2Int pos) { }

    protected override void UnloadChunk(Chunk chunk, Vector2Int chunkPos) {
        if (chunk.MustSave()) {
            this.chunkIO.AddChunkToSave(chunk);
        }
        this.loadedChunks.RemoveSwapBack(chunk);
    }

    public void TryLoadOrGenerate(Vector2Int chunkPos) {
        if (!this.chunkIO.canRead) return;

        var chunk = LoadFromFileBuffer(chunkPos);

        if (chunk == null) {
            chunk = ServerTerrainGenerator.s_instance.Generate(chunkPos);
        }
        chunk.isDirty = false;
        this.loadedChunks.Add(chunk);
    }

    Chunk LoadFromFileBuffer(Vector2Int chunkPos) {
        var (success, chunk) = this.chunkIO.TryGet(chunkPos);
        if (!success) return null;
        else return chunk;
    }

    public override void SaveAll() {
        Chunk chunk;
        while ((chunk = this.loadedChunks.FirstOrDefault()) != null) {
            UnloadChunk(chunk, chunk.position);
        }

        this.chunkIO.AddChunksToSave(this.loadedChunks);
        this.chunkIO.Tick(); // block?
    }


}
