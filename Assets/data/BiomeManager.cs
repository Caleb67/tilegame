
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Biome Manager",
    menuName = "Generation/Biome Manager"
)]
public class BiomeManager : ScriptableObject {

    public List<BiomesByVariant> biomesByVariants = new();

    public static BiomeManager s_instance { get; private set; }

    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }


    const float TEMPERATURE_SCALE = 6F;
    const float HUMIDITY_SCALE = 6F;

    public BiomeDefinition GetBiome(Vector2Int chunkPos, uint variantId) {
        var (temp, humidity) = GetClimate(chunkPos, variantId);
        var biome = GetClosestClimate(variantId, new(temp, humidity));
        return biome;
    }

    public (float temp, float humidity) GetClimate(Vector2Int chunkPos, uint variantId) {
        var temperature = noise.snoise(new float2(-chunkPos) * (1 / TEMPERATURE_SCALE));
        var humidity = noise.snoise(new float2(chunkPos) * (1 / HUMIDITY_SCALE));

        temperature = Mathf.Clamp01((temperature + 1) / 2);
        humidity = Mathf.Clamp01((humidity + 1) / 2);

        var variant = TerrainManager.s_instance.variants[(int)variantId];

        var preferredTemp = variant.temperature;
        var preferredHumidity = variant.humidity;
        var impact = variant.climateImpact;

        temperature = Mathf.Lerp(temperature, preferredTemp, impact);
        humidity = Mathf.Lerp(humidity, preferredHumidity, impact);

        return (temperature, humidity);
    }

    public BiomeDefinition GetClosestClimate(uint variantId, Vector2 climate) {
        var variant = this.biomesByVariants
            .FirstOrDefault(
                it => it.variantId == variantId
            );
        if (variant is null) return TGDebug.LogErrorAndReturn(
            $"no biome set for variant id {variantId}",
            BiomeDefinition.MISSING
        );

        BiomeDefinition? lowest = variant.biomes.FirstOrDefault();
        var lowestDistance = float.MaxValue;

        foreach (var biome in variant.biomes) {
            var biomePos = new Vector2(biome.temperature, biome.humidity);
            var distance = Vector2.Distance(climate, biomePos);
            if (distance < lowestDistance) {
                lowestDistance = distance;
                lowest = biome;
            }
        }

        return lowest ?? TGDebug.LogErrorAndReturn(
            $"no biomes made for variant id {variantId}",
            BiomeDefinition.MISSING
        );
    }
}