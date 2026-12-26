

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using static System.Linq.Enumerable;

public class TerrainDisplay {
    public const int DEFAULT_SIZE = 64;

    public uint seed = DEFAULT_SIZE;
    public uint size = DEFAULT_SIZE;

    public async Task<Texture2D> RedrawTerrain(TerrainManager terrain) {
        await Awaitable.BackgroundThreadAsync();

        var positions = from x in Range(0, (int)this.size)
                        from y in Range(0, (int)this.size)
                        select new Vector2Int(y, x);

        List<Color> pixelData = new((int)(this.size * this.size));

        foreach (var pos in positions) {
            var pixelColor = GetPixel(pos, terrain);
            pixelData.Add(pixelColor);
        }

        await Awaitable.MainThreadAsync();

        var texture = new Texture2D((int)this.size, (int)this.size);
        texture.filterMode = FilterMode.Point;
        texture.SetPixels(pixelData.ToArray());
        texture.Apply();
        return texture;
    }

    const float FLATTEN = 0.3F;
    public Color GetPixel(Vector2Int position, TerrainManager terrain) {
        var noise = terrain.GetNoise(position, this.seed);
        var (variant, _) = terrain.GetVariantFromValue(noise);

        var flattenedNoise = FLATTEN + (noise * (1F - FLATTEN));

        return (variant?.color ?? Color.white) * flattenedNoise;
    }
}