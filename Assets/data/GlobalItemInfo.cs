using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalItemInfo", menuName = "Scriptable Objects/GlobalItemInfo")]
public class GlobalItemInfo : ScriptableObject {

    [Serializable]
    public struct ItemDefinition {
        public uint sizeUnits;
        public string name;
    }


    public List<ItemDefinition> itemDefinitions = new(256);

    [Serializable]
    public struct TileItemContents {
        public static TileItemContents NONE = new() { items = new() };
        public List<Item> items;
        public Essence essence;
    }

    [Serializable]
    public struct EssenceItem {
        public int id;
        public Color essenceColor;
    }


    [DictionaryDisplay(keyLabel = "Tile ID", valueLabel = "Item Contents")]
    [SerializeField] public Dictionary<int, TileItemContents> tileItemContents = new(256);

    [DictionaryDisplay(keyLabel = "Essence", valueLabel = "Item ID")]
    [SerializeField] public Dictionary<Essence, EssenceItem> essenceItems = new(4);

    [field: SerializeField]
    public Essence noEssenceValue { get; private set; }

    public static GlobalItemInfo s_instance {
        get; private set;
    }



    public EssenceItem? GetEssence(Essence essence) {
        if (essence is Essence.NONE) return null;
        if (this.essenceItems.ContainsKey(essence)) {
            return this.essenceItems[essence];
        }
        else return null;
    }

    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }
}
