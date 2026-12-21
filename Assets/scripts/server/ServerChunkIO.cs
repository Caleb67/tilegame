
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class ServerChunkIO {
    Task<LevelData.LevelChunkData> levelChunkDataResult;
    ConcurrentDictionary<Vector2Int, Chunk> chunks = new();

    public bool canRead => this.levelChunkDataResult.IsCompletedSuccessfully;

    String saveName;
    uint saveThreshold;

    public ServerChunkIO(
        String saveName,
        uint saveThreshold = 1
    ) {
        this.saveName = saveName;
        this.saveThreshold = saveThreshold;
        this.levelChunkDataResult = LevelData.LoadChunksFromFile(saveName);
    }

    public void AddChunkToSave(Chunk chunk) {
        this.chunks[chunk.position] = chunk.Clone();
    }

    public void AddChunksToSave(IEnumerable<Chunk> chunks) {
        foreach (var chunk in chunks) {
            this.chunks[chunk.position] = chunk.Clone();
        }
    }

    public void Tick() {
        if (this.chunks.Count >= this.saveThreshold) {
            Task.Run(SaveFileBuffer);
        }
    }

    async Task SaveFileBuffer() {
        var saveName = this.saveName;
        Dictionary<Vector2Int, Chunk> chunksToSave = this.chunks
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value.Clone()
            );
        this.chunks.Clear();

        await Awaitable.BackgroundThreadAsync();

        var storedChunkData = this.levelChunkDataResult.Result;

        foreach (var chunk in storedChunkData.chunks) {
            var success = chunksToSave.Remove(
                chunk.position,
                out var queuedChunk
            );
            if (!success) continue;
            else {
                chunk.ReplaceWith(queuedChunk);
            }
        }

        foreach (var chunk in chunksToSave.Values) {
            storedChunkData.chunks.Add(chunk);
        }

        await LevelData.SaveChunks(saveName, storedChunkData);
    }

    public (bool success, Chunk chunk) TryGet(Vector2Int chunkPos) {
        Assert.IsTrue(this.canRead);

        var levelChunkData = this.levelChunkDataResult.Result;

        var result = levelChunkData.chunks
            .FirstOrDefault(it => it.position == chunkPos);

        result?.MarkRequiresSave();

        if (result == null) return (false, null);
        else return (true, result);
    }

}