using Unity.VisualScripting;
using UnityEngine;

public class SaveState : MonoBehaviour {
    [Header("Debug")]
    [SerializeField] bool saveOnExit;
    [Header("Data")]
    [SerializeField] TerrainGenerator terrainGenerator;
    [SerializeField] Transform player;
    [SerializeField] PlayerData playerData;
    
    public void RunSave() {
        this.terrainGenerator.SetShouldSave();
        this.playerData.inventory.Save();
        SaveMetadata();
        this.terrainGenerator.Tick();
    }

    public void Start() {
        this.playerData.Load();
        this.playerData.inventory.LoadFromFile();
    }

    void OnApplicationQuit() {
        ChunkManager.s_instance.CleanTickers();
        #if UNITY_EDITOR
        if (this.saveOnExit) RunSave();
        #else
        RunSave();
        #endif
        
    }

    void SaveMetadata() {
        var data = LevelData.LoadFromFile(this.playerData.savePath);
        data.saveName = this.playerData.savePath;
        data.saveSeed = this.playerData.saveSeed;
        data.playerPositon = this.player.position;
        data.isSandboxMode = this.playerData.isSandboxMode;
        LevelData.Save(this.playerData.savePath, data);
    }
}