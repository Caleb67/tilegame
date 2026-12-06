using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreateNewSave : MonoBehaviour {
    [SerializeField] TMP_InputField saveNameInputField;
    [SerializeField] TMP_InputField seedInputField;
    [SerializeField] Toggle sandboxModeToggle;

    [SerializeField] uint initialInventoryCapacity;
    [SerializeField] ChunkGameObject spawnChunkPrefab;
    public void OnClick() {
        var newSaveName = this.saveNameInputField.text;
        if (string.IsNullOrWhiteSpace(newSaveName)) return;
        if (Files.ExistsSave(newSaveName)) return;

        var seed = ChooseSeed();


        var levelInfo = new LevelData.LevelInfo {
            players = new(),
            saveName = newSaveName,
            saveSeed = seed,
            isSandboxMode = this.sandboxModeToggle.isOn
        };

        var newData = new LevelData();
        newData.chunks.chunks = new() {
            this.spawnChunkPrefab.chunk.Clone()
        };
        newData.chunks.chunks[0].MarkRequiresSave();

        LevelData.SaveChunksSync(newSaveName, newData.chunks);
        LevelData.SaveInfoSync(newSaveName, levelInfo);

        this.saveNameInputField.text = "";
        this.seedInputField.text = "";

        var thisSceneId = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(thisSceneId);
    }

    int ChooseSeed() {
        var chosenSeed = this.seedInputField.text;
        if (string.IsNullOrEmpty(chosenSeed)) {
            return new System.Random().Next();
        }
        else return int.Parse(chosenSeed);
    }
}