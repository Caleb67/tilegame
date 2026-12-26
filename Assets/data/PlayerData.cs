using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject {
    [field: SerializeField]
    public uint baseInventoryCapacity {
        get; private set;
    }

    public String saveName = "dev_save";
    public String metaSavePath = "dev_save.meta.json";
    public String chunksSavePath = "dev_save.chunks.json";
    public uint saveSeed = 10;
    public bool isSandboxMode;

    [field: Space(10)]
    [field: SerializeField]
    public Inventory inventory { get; set; }

    public PlayerInfo myPlayer;

    public static PlayerData s_instance {
        get; private set;
    }

    public void Load() {
        if (s_instance == null) {
            s_instance = this;
        }
    }

    void OnEnable() {
        Load();
    }


}
