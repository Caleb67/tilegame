using System;
using System.Collections.Generic;

[Serializable]
public class BiomesByVariant : IBiomeOrVariant {
    public List<BiomeDefinition> biomes = new();
    public uint variantId;

    public String displayName {
        get {
            var TERRAIN_MANAGER = TerrainManager.s_instance;
            if (TERRAIN_MANAGER.variants.Count <= this.variantId) {
                return "MISSING VARIANT";
            }
            else return TERRAIN_MANAGER
                .variants[(int)this.variantId]
                .name;
        }
    }

}