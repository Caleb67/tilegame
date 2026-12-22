
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FillTileSelectionMenu : MonoBehaviour {
    [SerializeField] Transform tileListPanel;
    [SerializeField] GlobalItemInfo globalItemInfo;

    [SerializeField] GameObject tileEntryPrefab;

    void Start() {
        var TILE_MANAGER = TileManager.s_instance;
        var tiles = TILE_MANAGER.entries;
        //var validStartIdx = this.globalTileInfo.placeablesStartID;
        //var validEndIdx = this.globalTileInfo.placeablesEndID;

        foreach (var tileEntry in tiles) {
            //if (tileEntry == null) continue;
            if (!tileEntry.placeable) {
                continue;
            }

            var tileId = tiles.IndexOf(tileEntry);

            var sprite = TILE_MANAGER.GetSpriteForTile(tileId);
            var name = tileEntry.name;
            var tileEntryDisplay = Instantiate(this.tileEntryPrefab, this.tileListPanel);

            var image = tileEntryDisplay
                    .GetComponentInChildren<TileEntryIcon>()
                    .GetComponent<Image>();

            var tileEntryInfo = tileEntryDisplay.GetComponentInChildren<TileEntryName>();

            var nameField = tileEntryInfo.GetComponent<TextMeshProUGUI>();

            tileEntryInfo.tileId = (byte)tileId;
            image.sprite = sprite;
            nameField.text = name.ToUpper();
        }
    }
}
