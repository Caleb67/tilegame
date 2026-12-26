
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSelection : MonoBehaviour {
    [SerializeField] PlayerData playerData;

    public const int WORLD_SCENE_ID = 1;

    SaveEntryName saveEntryInfo;
    GameTypeManager gameTypeManager;
    TMP_InputField portField;

    public void Start() {
        this.saveEntryInfo = GetComponentInChildren<SaveEntryName>();
        this.gameTypeManager = FindAnyObjectByType<GameTypeManager>();
        this.portField = this.gameTypeManager.portField.GetComponent<TMP_InputField>();
    }
    public void OnClick() {
        var type = this.gameTypeManager.gameType;
        if (type is not (GameType.SINGLEPLAYER or GameType.HOST)) return;

        if (type is GameType.HOST) {
            var success = ushort.TryParse(
                this.portField.text,
                out ushort port
            );
            if (!success) return;
            else GameData.s_port = port;
        }
        var saveInfo = this.saveEntryInfo.levelInfo;
        this.playerData.metaSavePath = saveInfo.metaSavePath;
        this.playerData.chunksSavePath = saveInfo.chunksSavePath;
        this.playerData.saveName = saveInfo.saveName;
        this.playerData.saveSeed = (uint)saveInfo.saveSeed;
        this.playerData.isSandboxMode = saveInfo.isSandboxMode;

        SceneManager.LoadScene(WORLD_SCENE_ID);
    }
}