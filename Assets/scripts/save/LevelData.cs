
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class LevelData {
    [Serializable]
    public struct LevelInfo {
        public List<PlayerInfo> players;
        public String saveName;
        [NonSerialized] public String metaSavePath;
        [NonSerialized] public String chunksSavePath;
        public int saveSeed;
        public bool isSandboxMode;

        public bool IsValid() =>
            this.saveName is not null
            && this.players is not null;
    }

    [Serializable]
    public struct LevelChunkData {
        public List<Chunk> chunks;
    }
    public LevelInfo levelInfo;
    public LevelChunkData chunks = new();


    public static async Task<LevelChunkData> LoadChunksFromFile(String saveName) {
        var dataPath = Files.savesPath;
        await Awaitable.BackgroundThreadAsync();

        var filePath = Files.GetOrCreatePath(dataPath, $"{saveName}.chunks.json");

        var json = await File.ReadAllTextAsync(filePath);

        return JsonUtility.FromJson<LevelChunkData>(json);
    }
    public static async Task<LevelInfo> LoadInfoFromFile(String saveName) {
        var dataPath = Files.savesPath;
        await Awaitable.BackgroundThreadAsync();

        var filePath = Files.GetOrCreatePath(dataPath, $"{saveName}.meta.json");
        var chunksPath = Files.GetOrCreatePath(dataPath, $"{saveName}.chunks.json");

        var json = await File.ReadAllTextAsync(filePath);
        var result = JsonUtility.FromJson<LevelInfo>(json);

        result.metaSavePath = filePath;
        result.chunksSavePath = chunksPath;

        return result;
    }

    public static LevelChunkData LoadChunksFromFileSync(String saveName) {
        return LoadChunksFromFile(saveName).Result;
    }
    public static LevelInfo LoadInfoFromFileSync(String saveName) {
        return LoadInfoFromFile(saveName).Result;
    }

    public static void SaveInfoSync(String saveName, LevelInfo data) {
        var metadataPath = Files.GetOrCreatePath(Files.savesPath, $"{saveName}.meta.json");

        var metadataOut = JsonUtility.ToJson(data);

        File.WriteAllText(metadataPath, metadataOut);
    }

    public static void SaveChunksSync(String saveName, LevelChunkData chunks) {
        var chunkDataPath = Files.GetOrCreatePath(Files.savesPath, $"{saveName}.chunks.json");
        var chunkdataOut = JsonUtility.ToJson(chunks);
        File.WriteAllText(chunkDataPath, chunkdataOut);
    }

    public static async Task SaveChunks(String saveName, LevelChunkData chunks) {
        var dataPath = Files.savesPath;

        await Awaitable.BackgroundThreadAsync();

        var chunkDataPath = Files.GetOrCreatePath(dataPath, $"{saveName}.chunks.json");

        var chunkdataOut = JsonUtility.ToJson(chunks);
        await File.WriteAllTextAsync(chunkDataPath, chunkdataOut);
    }
}
