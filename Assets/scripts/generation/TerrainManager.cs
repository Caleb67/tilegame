
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Terrain Definition",
    menuName = "Generation/Terrain Definition"
)]
public class TerrainManager : ScriptableObject {
    [Serializable]
    public struct Noise {
        [Serializable]
        public enum Type {
            PERLIN = 0,
            WORLEY = 1,
            SIMPLEX = 2
        }

        public Type type;

        [Space(10)]
        [Range(-1f, 1f)]
        public float scaleX;
        [Range(-1f, 1f)]
        public float scaleY;

        [Space(5)]
        [Range(0f, 1f)]
        public float weight;

        [Space(5)]
        [Min(0f)]
        public float amplitude;

        public float Get(float x, float y, float offsetX, float offsetY) {
            var value = this.type switch {
                Type.PERLIN => Mathf.PerlinNoise(
                    (x * this.scaleX) + offsetX,
                    (y * this.scaleY) + offsetY
                ),
                Type.WORLEY => noise.cellular(
                    new float2(
                        x * this.scaleX + offsetX,
                        y * this.scaleY + offsetY
                    )
                ).x,
                Type.SIMPLEX => Mathf.Clamp01(
                    (noise.snoise(new float2(
                        x * this.scaleX + offsetX,
                        y * this.scaleY + offsetY
                    ))
                    + 1)
                    / 2
                ),
                _ => throw new NotImplementedException()
            };

            return Amplify(value);
        }

        public float Amplify(float value) {
            var remapped = Mathf.Clamp(
                (value * 2) - 1,
                -1f, 1f
            );

            var amplified = remapped * this.amplitude;

            return Mathf.Clamp01(
                (amplified + 1) / 2
            );
        }

        public static float Average(
            float x, float y, float offsetX, float offsetY,
            IEnumerable<Noise> noiseLayers
        ) {
            var total = noiseLayers.Sum(it => it.weight * it.Get(x, y, offsetX, offsetY));
            var weightTotal = noiseLayers.Sum(it => it.weight);
            return total / weightTotal;
        }
    }

    [Header("Noise")]
    public List<Noise> noiseLayers = new();

    [Serializable]
    public struct Variant {
        public String name;
        public Color color;
        [Range(0f, 1f)]
        public float lowerThreshold;

        [Range(0f, 1f)]
        public float humidity;

        [Range(0f, 1f)]
        public float temperature;

        [Range(0f, 1f)]
        public float climateImpact;
    }

    [SerializeField]
    public List<Variant> variants = new();

    [Space(10)]
    [SerializeField]
    public float scaleX;
    [SerializeField]
    public float scaleY;

    public const float NOISE_OFFSET = 10_000F;
    public float GetNoise(Vector2Int chunkPos, uint seed) {
        float x = chunkPos.x + 0.001f;
        float y = chunkPos.y + 0.001f;

        var random = Unity.Mathematics.Random.CreateFromIndex(seed);
        var offsetX = (float)random.NextDouble() * NOISE_OFFSET;
        var offsetY = (float)random.NextDouble() * NOISE_OFFSET;

        var noise = Noise.Average(
            x, y,
            offsetX, offsetY,
            this.noiseLayers
        );

        return noise;
    }

    public const float FEATURE_OFFSET = -10_000F;
    public float GetFeatureNoise(Vector2Int chunkPos, uint seed) {
        float x = chunkPos.x + 0.001f;
        float y = chunkPos.y + 0.001f;

        var random = Unity.Mathematics.Random.CreateFromIndex(seed);
        var offsetX = (float)random.NextDouble() * FEATURE_OFFSET;
        var offsetY = (float)random.NextDouble() * FEATURE_OFFSET;

        var noise = Mathf.Clamp01(Mathf.PerlinNoise(
            (x * this.scaleX) + offsetX,
            (y * this.scaleY) + offsetY
        ));

        return noise;
    }

    public (Variant?, uint idx) GetVariantFromValue(float value) {
        foreach (var (variant, idx) in this.variants.Select((it, idx) => (it, idx))) {
            if (value >= variant.lowerThreshold) {
                return (variant, (uint)idx);
            }
        }
        Debug.LogError($"no variants match noise value {value}");
        return (null, 0);
    }

    public static TerrainManager s_instance { get; private set; }
    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }
}