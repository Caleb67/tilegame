using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FillPlayerEntries : MonoBehaviour {
    [SerializeField] Transform playerListPanel;

    [SerializeField] PlayerSelection playerEntryPrefab;

    void Start() {
        var selectionManager = GameData.s_playerSelectionManager;
        var entries = selectionManager.entries;

        foreach (var entry in entries) {
            var playerEntryObject = Instantiate(
                this.playerEntryPrefab, this.playerListPanel
            );
            playerEntryObject.playerName = entry;
            var nameField = playerEntryObject.GetComponentInChildren<TextMeshProUGUI>();
            nameField.text = entry.ToUpper();
        }
    }
}
