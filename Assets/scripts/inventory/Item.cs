
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
[Serializable]
public struct Item : INetworkSerializable {
    public int id;
    public uint count;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter {
        serializer.SerializeValue(ref this.id);
        serializer.SerializeValue(ref this.count);
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(Item))]
public class ItemPropertyDrawer : PropertyDrawer {
    const string ACTUAL_ID_LABEL = "(Actual ID: {0})";
    public override VisualElement CreatePropertyGUI(SerializedProperty property) {

        var id = property.FindPropertyRelativeOrFail(nameof(Item.id));
        var count = property.FindPropertyRelativeOrFail(nameof(Item.count));

        var root = new VisualElement();

        var allItems = GetItems();
        var selectedItem = TryGet(id.intValue);

        var idDisplay = new Label(
            string.Format(ACTUAL_ID_LABEL, id.intValue)
        );
        idDisplay.style.paddingLeft = new StyleLength(10f);
        idDisplay.style.fontSize = new StyleLength(10f);
        idDisplay.style.unityFontStyleAndWeight = new(UnityEngine.FontStyle.Bold);

        var idField = new DropdownField("Item", allItems, selectedItem);
        idField.RegisterValueChangedCallback(
            change => {
                id.intValue = allItems.IndexOf(change.newValue);
                idDisplay.text = string.Format(ACTUAL_ID_LABEL, id.intValue);
            }
        );

        root.Add(idField);
        root.Add(idDisplay);

        var countField = new PropertyField(count);
        root.Add(countField);

        return root;
    }

    string TryGet(int itemId) {
        var allItems = GetItems();
        if (allItems.Count > itemId) {
            Debug.LogError($"item id {itemId} does not exist, resorting to highest id");
            return allItems.Last();
        }
        else return allItems[itemId];
    }

    List<string> GetItems() {
        var items = GlobalItemInfo.s_instance.itemDefinitions;
        return items.Select(it => it.name).ToList();
    }
}
#endif