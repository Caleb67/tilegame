using System;
using UnityEngine;

[Serializable]
public struct Feature {
    public ChunkGameObject chunkPrefab;

    [Range(0f, 1f)]
    public float noiseThreshold;
}