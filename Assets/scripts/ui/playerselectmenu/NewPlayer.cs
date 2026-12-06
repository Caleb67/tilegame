
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class NewPlayer : MonoBehaviour {
    [SerializeField] TMP_InputField newPlayerNameField;

    public void OnClick() {
        var name = this.newPlayerNameField.text;
        if (string.IsNullOrWhiteSpace(name)) return;

        var playerSelection = GameData.s_playerSelectionManager;
        playerSelection.MakeNewPlayer(name);
    }
}