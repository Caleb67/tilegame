using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

public static class Noise {
    public static float Random2D(Vector2Int pos)
        => (float)xxHash3.Hash64(pos).x / uint.MaxValue;

    public static float Scattered2D(Vector2Int pos, float scale) {
        var threshold = 1f / scale + 0.001f;
        var noise = Noise.Random2D(pos);
        if (noise <= threshold) return 1f - noise;
        else return 0;
    }
}