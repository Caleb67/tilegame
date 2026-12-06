using TMPro;
using UnityEngine;

public class Coordinates : MonoBehaviour {
    [SerializeField] TextMeshProUGUI coordinateDisplay;

    PlayerPosition playerPosition;

    public void SetPlayer(PlayerPosition playerPosition) {
        this.playerPosition = playerPosition;
    }

    void Update() {
        if (this.playerPosition == null) return;
        var pos = this.playerPosition.worldTilePos.Value;
        this.coordinateDisplay.text = $"({pos.x},{pos.y})";
    }
}
