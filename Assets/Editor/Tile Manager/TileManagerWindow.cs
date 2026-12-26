using System;
using System.Linq;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class TileManagerWindow : EditorWindow {

    [MenuItem("Tile Game/Tile Manager")]
    public static void ShowWindow() {
        TileManagerWindow window = GetWindow<TileManagerWindow>();
        window.titleContent = new GUIContent("Tile Manager");
    }

    [SerializeField]
    VisualTreeAsset visualTreeAsset = default;

    [SerializeField]
    VisualTreeAsset tileEntryAsset = default;

    [SerializeField]
    TileManager tileManager;

    byte? currentIndex;
    VisualElement lastSelected;

    VisualElement tileList;
    VisualElement tileInspector;
    VisualElement controls;

    public const String TILE_VIEW = "tileview";
    public const String TILE_INSPECTOR = "tileinspector";
    public const String CONTROLS = "controls";

    public const String TILE_SELECT_CLASS = "tile-entry--selected";
    public const String TILE_REGULAR_CLASS = "tile-entry";

    public void CreateGUI() {
        VisualElement root = this.rootVisualElement;
        this.visualTreeAsset.CloneTree(root);

        this.tileList = root
            .Q<ScrollView>(TILE_VIEW)
            .Children()
            .First();

        this.tileInspector = root
            .Q(TILE_INSPECTOR)
            .Children()
            .First();

        this.controls = root
            .Q(TILE_INSPECTOR)
            .Q(CONTROLS);

        FillTilesList();
        BindTileInspector();
        BindControls();
    }

    void RefreshTilesList() {
        this.tileList.Clear();
        FillTilesList();
    }

    void FillTilesList() {
        foreach (var tileEntry in this.tileManager.entries) {
            AddEntryToView(tileEntry.name, tileEntry.tile);
        }
    }

    void AddEntryToView(String name, TileBase tile) {
        VisualElement tileEntry = new();
        this.tileEntryAsset.CloneTree(tileEntry);
        tileEntry.Q<Label>("name").text = name;

        var icon = GetSpriteForTile(tile);
        tileEntry.Q<Image>("icon").sprite = icon;

        tileEntry.RegisterCallback<MouseDownEvent>(OnTileEntrySelected);

        tileEntry.EnableInClassList(TILE_SELECT_CLASS, false);
        tileEntry.EnableInClassList(TILE_REGULAR_CLASS, true);

        this.tileList.Add(tileEntry);
    }

    void OnTileEntrySelected(MouseDownEvent evt) {
        var entryDisplay = (VisualElement)evt.currentTarget;

        var idx = this.tileList.IndexOf(entryDisplay);
        Assert.IsTrue(idx != -1);
        this.currentIndex = (byte)idx;

        FocusTileEntry(entryDisplay);
        RefreshTileInspector();

        //Debug.Log($"selected entry {idx}");
    }
    void FocusTileEntry(VisualElement entry) {
        this.lastSelected?.EnableInClassList(TILE_SELECT_CLASS, false);
        this.lastSelected?.EnableInClassList(TILE_REGULAR_CLASS, true);

        this.lastSelected = entry;

        this.lastSelected.EnableInClassList(TILE_SELECT_CLASS, true);
        this.lastSelected.EnableInClassList(TILE_REGULAR_CLASS, false);
    }
    void UpdateEntry() {
        Assert.IsTrue(this.currentIndex != null);

        var entry = this.tileManager.entries[this.currentIndex.Value];

        var entryDisplay = this.tileList.Children().ElementAt(this.currentIndex.Value);
        Assert.IsTrue(entry != null);

        entryDisplay.Q<Label>().text = entry.name;
        entryDisplay.Q<Image>().sprite = GetSpriteForTile(entry.tile);
    }

    TileManager.TileEntry GetEntry() {
        Assert.IsTrue(this.currentIndex != null);
        return this.tileManager.entries[this.currentIndex.Value];
    }

    void ChangeEntryIndex(int newIndex) {
        Assert.IsTrue(this.currentIndex != null);

        this.tileManager.entries.TrySwap(
            this.currentIndex.Value,
            newIndex,
            out var _
        );
        this.currentIndex = (byte)newIndex;
        RefreshTilesList();

        var entryDisplay = this.tileList
            .Children()
            .ElementAt(this.currentIndex.Value);

        FocusTileEntry(entryDisplay);
    }

    void UpdateTileInspector() {
        if (this.currentIndex is null) {
            this.tileInspector.visible = false;
        }
        else this.tileInspector.visible = true;
    }
    void BindTileInspector() {
        UpdateTileInspector();

        var nameField = this.tileInspector.Q<TextField>("tilename");
        nameField.RegisterValueChangedCallback(
            change => {
                GetEntry().name = change.newValue;
                UpdateEntry();
            }
        );

        var tileField = this.tileInspector.Q<ObjectField>("tileasset");
        tileField.RegisterValueChangedCallback(
            change => {
                GetEntry().tile = (TileBase)change.newValue;
                UpdateEntry();
            }
        );

        var idField = this.tileInspector.Q<IntegerField>("tileindex");
        idField.RegisterValueChangedCallback(
            change => {
                if (change.newValue >= this.tileManager.maxEntries) {
                    idField.SetValueWithoutNotify(
                        this.tileManager.maxEntries - 1
                    );
                }
                else if (change.newValue >= this.tileManager.entries.Count) {
                    idField.SetValueWithoutNotify(
                        this.tileManager.entries.Count - 1
                    );
                }
                else if (change.newValue < 0) idField.SetValueWithoutNotify(0);
                else idField.SetValueWithoutNotify(change.newValue);

                ChangeEntryIndex(idField.value);
            }
        );

        var exclusivityField = this.tileInspector.Q<EnumField>("tileexclusivity");
        exclusivityField.RegisterValueChangedCallback(
            change => {
                GetEntry().exclusivity = (TileExclusivity)change.newValue;
                UpdateEntry();
            }
        );

        var placeableField = this.tileInspector.Q<Toggle>("placeable");
        placeableField.RegisterValueChangedCallback(
            change => {
                GetEntry().placeable = change.newValue;
                UpdateEntry();
            }
        );

        var behaviourField = this.tileInspector.Q<ObjectField>("behaviour");
        behaviourField.RegisterValueChangedCallback(
            change => {
                GetEntry().behaviour = (TileBehaviour)change.newValue;
                UpdateEntry();
            }
        );

        // note: skipping contents field, is PropertyField
        // note: skipping tintstrength field, is PropertyField

    }
    void RefreshTileInspector() {
        UpdateTileInspector();
        if (!this.tileInspector.visible) return;

        var entry = this.tileManager.entries[this.currentIndex.Value];

        var nameField = this.tileInspector.Q<TextField>("tilename");
        nameField.value = entry.name;

        var tileField = this.tileInspector.Q<ObjectField>("tileasset");
        tileField.SetValueWithoutNotify(entry.tile);

        var idField = this.tileInspector.Q<IntegerField>("tileindex");
        idField.SetValueWithoutNotify(this.currentIndex.Value);

        var exclusivityField = this.tileInspector.Q<EnumField>("tileexclusivity");
        exclusivityField.SetValueWithoutNotify(entry.exclusivity);

        var placeableField = this.tileInspector.Q<Toggle>("placeable");
        placeableField.SetValueWithoutNotify(entry.placeable);

        var behaviourField = this.tileInspector.Q<ObjectField>("behaviour");
        behaviourField.SetValueWithoutNotify(entry.behaviour);

        var serializedEntry = GetSerializedCurrentEntry();

        var serializedItemContents = serializedEntry.FindPropertyRelativeOrFail("contents");
        var contentsField = this.tileInspector.Q<PropertyField>("contents");
        contentsField.BindProperty(serializedItemContents);

        var serializedTintStrength = serializedEntry.FindPropertyRelativeOrFail("tintStrength");
        var tintStrengthField = this.tileInspector.Q<PropertyField>("tintstrength");
        tintStrengthField.BindProperty(serializedTintStrength);
    }

    SerializedProperty GetSerializedCurrentEntry() {
        var serializedTileManager = new SerializedObject(this.tileManager);
        var serializedEntries = serializedTileManager.FindPropertyOrFail("entries");
        return serializedEntries.GetArrayElementAtIndex((int)this.currentIndex);
    }


    void BindControls() {
        var remove = this.controls.Q("remove");
        var add = this.controls.Q("add");

        remove.RegisterCallback<MouseDownEvent>(OnRemove);
        add.RegisterCallback<MouseDownEvent>(OnAdd);
    }

    void OnRemove(MouseDownEvent evt) {
        if (this.currentIndex is null) return;

        this.tileManager.entries.RemoveAt(
            this.currentIndex.Value
        );

        this.lastSelected = null;

        RefreshTilesList();

        if (this.currentIndex > 0) {
            this.currentIndex -= 1;
            var entryDisplay = this.tileList
                .Children()
                .ElementAt(this.currentIndex.Value);

            FocusTileEntry(entryDisplay);
        }
        else this.currentIndex = null;

        RefreshTileInspector();
    }

    public const String NEW_TILE_NAME = "NEW TILE";

    void OnAdd(MouseDownEvent evt) {
        var success = this.tileManager.AddEntry(
            new TileManager.TileEntry() {
                name = NEW_TILE_NAME,
                //exclusivity = TileExclusivity.Any
            }
        );
        if (!success) return;

        RefreshTilesList();

        this.currentIndex = (byte?)(this.tileManager.entries.Count - 1);

        var entryDisplay = this.tileList
            .Children()
            .ElementAt(this.currentIndex.Value);

        this.lastSelected = null;
        FocusTileEntry(entryDisplay);

        RefreshTileInspector();
    }


    static Sprite GetSpriteForTile(TileBase tile) {
        return tile switch {
            Tile t => t.sprite,
            AnimatedTile t => t.m_AnimatedSprites[0],
            null => null,
            _ => throw new ArgumentException($"not a valid tile to fetch sprite for tile id {tile.name}")
        };
    }
}
