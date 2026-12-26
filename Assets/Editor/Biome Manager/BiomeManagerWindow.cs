

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class BiomeManagerWindow : EditorWindow {
    [MenuItem("Tile Game/Biome Manager")]
    public static void ShowWindow() {
        BiomeManagerWindow window = GetWindow<BiomeManagerWindow>();
        window.titleContent = new GUIContent("Biome Manager");
    }

    [SerializeField]
    VisualTreeAsset visualTreeAsset = default;

    [SerializeField] BiomeManager biomeManager;
    [SerializeField] TerrainManager terrainManager;

    VisualElement terrainInspector;
    ClimateDisplay climateDisplay;
    TreeView biomeTree;

    VisualElement displayDot {
        get {
            var dotElement = new VisualElement();
            dotElement.style.position = new(UnityEngine.UIElements.Position.Absolute);
            dotElement.style.transformOrigin = new(
                new TransformOrigin(Length.Percent(50), Length.Percent(50))
            );
            dotElement.style.color = Color.orangeRed;
            dotElement.style.backgroundColor = Color.orangeRed;
            dotElement.style.width = Length.Pixels(4);
            dotElement.style.height = Length.Pixels(4);
            return dotElement;
        }
    }

    VisualElement biomeInspector;

    uint? variantIdx = 0;
    uint? biomeIdx = 0;

    public void CreateGUI() {
        VisualElement root = this.rootVisualElement;
        this.visualTreeAsset.CloneTree(root);

        this.climateDisplay = root
            .Q("biomelist")
            .Q("preview")
            .Q<ClimateDisplay>("chart");

        this.biomeTree = root
            .Q("biomelist")
            .Q<TreeView>("content");
        this.biomeInspector = root
            .Q("biomeinspector")
            .Q("inspector")
            .Q("content");

        this.rootVisualElement.TrackSerializedObjectValue(
            new(this.biomeManager),
            _ => {
                RefreshDisplay();
                //RefreshBiomeTree();
                //RefreshBiomeInspector();
            }
        );
        this.biomeTree.TrackSerializedObjectValue(
            new(this.terrainManager),
            _ => {
                RefreshDisplay();
                UpdateBiomesByVariants();
                RefreshBiomeTree();
            }
        );

        CreateBiomeTree();
        RefreshDisplay();
        RefreshBiomeInspector();
        //BindBiomeInspector();
    }
    void RefreshDisplay() {
        if (this.variantIdx is null) return;
        if (this.biomeManager.biomesByVariants.Count <= this.variantIdx) {
            return;
        }

        var currentVariant = this.biomeManager.biomesByVariants[(int)this.variantIdx];
        var display = this.climateDisplay.GetDisplay();
        display.Clear();
        foreach (var value in currentVariant.biomes) {
            var tempPercent = value.temperature * 100F;
            var humidityPercent = value.humidity * 100F;

            var dotElement = this.displayDot;
            dotElement.style.left = Length.Percent(tempPercent);
            dotElement.style.top = Length.Percent(humidityPercent);
            display.Add(dotElement);
        }

        Task.Run(
            () => this.climateDisplay.Update(
                this.biomeManager.biomesByVariants[(int)this.variantIdx]
            )
        );
    }

    void UpdateBiomeInspector() {
        if (this.variantIdx is null || this.biomeIdx is null) {
            this.biomeInspector.visible = false;
        }
        else this.biomeInspector.visible = true;
    }
    void RefreshBiomeInspector() {
        UpdateBiomeInspector();

        if (this.variantIdx is null) return;
        SerializedObject biomeManager = new(this.biomeManager);
        var biomesByVariants = biomeManager.FindPropertyOrFail("biomesByVariants");
        var currentVariant = biomesByVariants.GetArrayElementAtIndex((int)this.variantIdx.Value);

        if (this.biomeIdx is null) return;
        var biomesList = currentVariant.FindPropertyRelativeOrFail("biomes");

        var currentBiome = biomesList.GetArrayElementAtIndex((int)this.biomeIdx.Value);

        var biomeField = this.biomeInspector.Q<PropertyField>("biomefield");
        biomeField.BindProperty(currentBiome);
    }

    void CreateBiomeTree() {
        this.biomeTree.SetRootItems(GetBiomeTreeData());

        this.biomeTree.makeItem =
            () => {
                var entry = new Label();
                entry.style.alignSelf = Align.Stretch;
                entry.style.width = Length.Percent(100);
                entry.style.height = Length.Percent(100);
                entry.style.unityTextAlign = TextAnchor.MiddleLeft;
                return entry;
            };

        this.biomeTree.bindItem =
            (element, idx) => {
                var label = element as Label;
                label.text = this.biomeTree
                    .GetItemDataForIndex<IBiomeOrVariant>(idx)
                    .displayName;
            };

        this.biomeTree.selectedIndicesChanged +=
            selected => {
                var entryIdx = selected.FirstOrDefault();
                var entry = this.biomeTree.GetItemDataForIndex<IBiomeOrVariant>(entryIdx);

                this.variantIdx = null;
                this.biomeIdx = null;

                if (entry is not null) {
                    var childId = this.biomeTree
                        .viewController
                        .GetIdForIndex(entryIdx);
                    var childIdx = this.biomeTree
                        .viewController
                        .GetChildIndexForId(childId);

                    if (entry is BiomesByVariant variant) {
                        this.variantIdx = (uint)childIdx;
                    }
                    if (entry is BiomeDefinition biome) {
                        var parentVariantId = this.biomeTree
                            .viewController
                            .GetParentId(childId);
                        var parentVariantIdx = this.biomeTree
                            .viewController
                            .GetChildIndexForId(parentVariantId);
                        this.variantIdx = (uint)parentVariantIdx;
                        this.biomeIdx = (uint)childIdx;
                    }

                }

                RefreshBiomeInspector();
                RefreshDisplay();
            };

        const string SRC_ID_KEY = "id";
        this.biomeTree.setupDragAndDrop +=
            args => {
                var startDragArgs = new StartDragArgs(args.startDragArgs.title, DragVisualMode.Move);
                startDragArgs.SetGenericData(
                    SRC_ID_KEY,
                    args.selectedIds.First()
                );
                var srcVariant = this.biomeTree
                        .GetItemDataForId<IBiomeOrVariant>(
                            args.selectedIds.First()
                        );
                if (srcVariant is not BiomeDefinition) {
                    return new StartDragArgs(args.startDragArgs.title, DragVisualMode.Rejected);
                }

                return startDragArgs;
            };

        this.biomeTree.dragAndDropUpdate +=
            args => {
                //if (src != this.biomeTree || src is null) return DragVisualMode.Rejected;

                if (args.target is null) return DragVisualMode.Rejected;
                if (args.target is not BiomesByVariant) return DragVisualMode.Rejected;
                else return DragVisualMode.Move;
            };

        this.biomeTree.handleDrop +=
            args => {
                //if (src != this.biomeTree || src is null) return DragVisualMode.Rejected;

                if (args.target is null) return DragVisualMode.Rejected;
                if (args.target is not BiomesByVariant target) return DragVisualMode.Rejected;

                var roots = this.biomeTree.GetRootIds();
                if (!roots.Contains(args.parentId)) {
                    return DragVisualMode.Rejected;
                }
                this.biomeTree.ExpandItem(args.parentId);

                var id = (int)args.dragAndDropData.GetGenericData(SRC_ID_KEY);
                if (roots.Contains(id)) {
                    return DragVisualMode.Rejected;
                }

                var srcParentId = this.biomeTree.viewController.GetParentId(id);

                var srcGroup = this.biomeTree.GetItemDataForId<BiomesByVariant>(srcParentId);
                var biomeIdInList = this.biomeTree.viewController.GetChildIndexForId(id);

                var toMove = srcGroup.biomes[biomeIdInList];
                srcGroup.biomes.RemoveAt(biomeIdInList);
                target.biomes.Add(toMove);

                var allExpanded = this.biomeTree.GetRootIds()
                    .Select((it, idx) => (it, idx))
                    .Where(it => this.biomeTree.IsExpanded(it.it))
                    .Select(it => it.idx)
                    .ToList();

                RefreshBiomeTree();

                foreach (var rootIdx in allExpanded) {
                    var newId = this.biomeTree
                        .GetRootIds()
                        .ElementAt(rootIdx);
                    this.biomeTree.ExpandItem(newId);
                }

                return DragVisualMode.Move;
            };
    }

    void RefreshBiomeTree() {
        this.biomeTree.SetRootItems(GetBiomeTreeData());
        this.biomeTree.RefreshItems();
    }

    IList<TreeViewItemData<IBiomeOrVariant>> GetBiomeTreeData() {
        var data = this.biomeManager.biomesByVariants;
        var id = 0;

        TreeViewItemData<IBiomeOrVariant> BiomeToTreeItem(BiomeDefinition biome) {
            return new TreeViewItemData<IBiomeOrVariant>(
                id++, biome
            );
        }

        TreeViewItemData<IBiomeOrVariant> VariantToTreeItem(BiomesByVariant variant) {
            var biomes = new List<TreeViewItemData<IBiomeOrVariant>>(
                variant.biomes.Select(
                    it => BiomeToTreeItem(it)
                )
            );
            return new TreeViewItemData<IBiomeOrVariant>(
                id++, variant, biomes
            );
        }

        return data
            .Select(variant => VariantToTreeItem(variant))
            .ToList();
    }


    void UpdateBiomesByVariants() {
        var variants = this.terrainManager.variants;
        var biomesByVariants = this.biomeManager.biomesByVariants;
        var difference = variants.Count - biomesByVariants.Count;
        var nextHighestId = biomesByVariants.Count;
        if (difference > 0) {
            // add difference to biomesByVariants
            while (difference-- != 0) {
                biomesByVariants.Add(new() {
                    variantId = (uint)nextHighestId++
                });
            }
        }
    }
}