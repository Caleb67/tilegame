
using System.Text;
using TMPro;
using UnityEngine;

public class HoverPanel : MonoBehaviour {
    [SerializeField] TextMeshProUGUI resourcesList;
    [SerializeField] TextMeshProUGUI essencesList;

    public void SetResourcesFor(int tileId) {
        if (tileId == 0) {
            return;
        }
        ClearPanel();
        var ITEM_DATA = GlobalItemInfo.s_instance;
        var TILE_MANAGER = TileManager.s_instance;

        var tileEntry = TILE_MANAGER.GetEntry((byte)tileId);
        var contents = tileEntry.contents;

        var list = new StringBuilder();
        foreach (var item in contents.items) {
            var itemName = ITEM_DATA.itemDefinitions[item.id].name;
            itemName = itemName.ToUpper();
            var itemCount = item.count;
            list.AppendLine($"{itemCount}x {itemName}");
        }
        this.resourcesList.text = list.ToString();

        var essenceInfo = ITEM_DATA.GetEssence(contents.essence);
        if (essenceInfo is null) return;
        ShowEssences(essenceInfo.Value);
    }

    void ClearPanel() {
        this.resourcesList.text = "";
        this.essencesList.text = "";
    }

    void ShowEssences(GlobalItemInfo.EssenceItem essenceInfo) {
        var ITEM_DATA = GlobalItemInfo.s_instance;

        var essenceItem = ITEM_DATA.itemDefinitions[essenceInfo.id];

        var essenceName = essenceItem.name;
        essenceName = essenceName.ToUpper();

        var essenceColor = ColorUtility.ToHtmlStringRGBA(essenceInfo.essenceColor);

        this.essencesList.text = $"<color=#{essenceColor}>{essenceName}</color>";
    }
}