
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class TerrainManagerWindow : EditorWindow {
    [MenuItem("Tile Game/Terrain Manager")]
    public static void ShowWindow() {
        TerrainManagerWindow window = GetWindow<TerrainManagerWindow>();
        window.titleContent = new GUIContent("Terrain Manager");
    }

    [SerializeField]
    VisualTreeAsset visualTreeAsset = default;

    TerrainDisplay terrainDisplay = new() { seed = 0, size = 64 };

    [SerializeField] TerrainManager terrainManager;
    SerializedObject serializedManager => new(this.terrainManager);

    VisualElement terrainInspector;
    Image noiseDisplay;

    public void CreateGUI() {
        VisualElement root = this.rootVisualElement;
        this.visualTreeAsset.CloneTree(root);

        this.noiseDisplay = root.Q("preview").Q<Image>("display");

        this.terrainInspector = root
            .Q<ScrollView>("terraininspector")
            .Children()
            .First();

        RequestRedraw();
        BindTerrainInspector();
    }

    void BindTerrainInspector() {
        this.rootVisualElement.TrackSerializedObjectValue(
            this.serializedManager,
            changedProperty => RequestRedraw()
        );

        var seedField = this.terrainInspector.Q<UnsignedIntegerField>("seed");
        seedField.RegisterValueChangedCallback(
            change => {
                this.terrainDisplay.seed = change.newValue;
                RequestRedraw();
            }
        );

        var noiseField = this.terrainInspector.Q<PropertyField>("noise");
        var noiseProperty = this.serializedManager.FindPropertyOrFail("noiseLayers");
        noiseField.BindProperty(
            noiseProperty
        );

        var variantsField = this.terrainInspector.Q<PropertyField>("variants");
        var variantsProperty = this.serializedManager.FindPropertyOrFail("variants");
        variantsField.BindProperty(
            variantsProperty
        );
    }

    void RequestRedraw() => Task.Run(
            async () => {
                var noiseTexture = await this.terrainDisplay.RedrawTerrain(this.terrainManager);
                this.noiseDisplay.image = noiseTexture;
            }
        );
}