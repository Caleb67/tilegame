
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameTypeManager : MonoBehaviour {
    [SerializeField] TMP_Dropdown gameTypeSelector;

    [SerializeField] Dictionary<int, GameType> gameTypes;

    [field: SerializeField] public GameObject portField { get; private set; }
    [SerializeField] GameObject addressField;
    [SerializeField] GameObject joinButton;

    public GameType gameType { get; private set; }

    void Start() {
        this.gameTypeSelector.onValueChanged.AddListener(
            OnTypeChange
        );
        var id = this.gameTypeSelector.value;
        this.gameType = this.gameTypes[id];
        GameData.s_gameType = this.gameType;
        SetOptions(this.gameType);
    }

    void OnTypeChange(int id) {
        this.gameType = this.gameTypes[id];
        GameData.s_gameType = this.gameType;
        SetOptions(this.gameType);
    }

    void SetOptions(GameType type) {
        var isHost = type is GameType.HOST;
        var isClient = type is GameType.CLIENT;

        this.portField.SetActive(isHost || isClient);
        this.addressField.SetActive(isClient);
        this.joinButton.SetActive(isClient);
    }
}