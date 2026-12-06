
using System;
using UnityEngine;

public class PlayerSelection : MonoBehaviour {
    public String playerName;
    public void OnClick() {
        FindAnyObjectByType<UIManager>().SetOrUnsetActiveUI(
            UIManager.UIType.PlayerSelection
        );

        GameData.s_playerSelectionManager.OnChooseEntry(this.playerName);
    }
}