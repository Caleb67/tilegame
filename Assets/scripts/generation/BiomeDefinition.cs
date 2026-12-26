using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
[Serializable]
public struct BiomeDefinition : IBiomeOrVariant {
    public static readonly BiomeDefinition MISSING = new() {
        color = Color.magenta,
        appliesTint = true,
        name = "MISSING BIOME"
    };

    public Color color;
    public bool appliesTint;

    [Range(0f, 1f)]
    public float temperature;
    [Range(0f, 1f)]
    public float humidity;

    public List<Feature> options;

    public String name;

    public String displayName => this.name;

    public Chunk GetChunk(float featureNoise) {
        foreach (var option in this.options) {
            if (featureNoise >= option.noiseThreshold) {
                var chunk = option.chunkPrefab.chunk.Clone();
                chunk.tintColor = this.appliesTint
                    ? this.color
                    : Color.white;
                return chunk;
            }
        }

        return TGDebug.LogErrorAndReturn(
            $"for biome {this.name}, feature noise value {featureNoise} does not match any chunks, defaulting to last",
            new Chunk()
        );
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(BiomeDefinition))]
public class BiomeDefinitionPropertyDrawer : PropertyDrawer {
    public override VisualElement CreatePropertyGUI(SerializedProperty property) {
        var root = new VisualElement();
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("name")));
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("color")));
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("appliesTint")));
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("temperature")));
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("humidity")));
        root.Add(new PropertyField(property.FindPropertyRelativeOrFail("options")));

        return root;
    }
}
#endif