
using UnityEngine;

public class SaveState : MonoBehaviour {
    [Header("Debug")]
    [SerializeField] bool saveOnExit;
    [Header("Data")]
    [SerializeField] PlayerData playerData;

    public void RunSave() {
        if (!GameData.isServer) return;

        var chunkManager = ServerChunkManager.s_instance;
        chunkManager.SetShouldSave();

        SaveMetadata();
        chunkManager.SaveAll();
    }

    public void Start() {
        this.playerData.Load();
        //this.playerData.inventory.Load().Wait();
    }

    void OnApplicationQuit() {
        if (!GameData.isServer) return;

        TickManager.s_instance.CleanTickers();
#if UNITY_EDITOR
        if (this.saveOnExit) RunSave();
#else
        RunSave();
#endif
    }

    void SaveMetadata() {
        var data = LevelData.LoadInfoFromFileSync(this.playerData.saveName);

        data.saveName = this.playerData.saveName;
        data.saveSeed = (int)this.playerData.saveSeed;
        data.isSandboxMode = this.playerData.isSandboxMode;
        data.players = ServerPlayersManager.s_instance.GetPlayersToSave();

        LevelData.SaveInfoSync(this.playerData.saveName, data);
    }

}