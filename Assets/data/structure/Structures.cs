
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Structures",
    menuName = "Scriptable Objects/Structures"
)]
public class Structures : ScriptableObject {

    [Header("Structures")]
    [DictionaryDisplay(keyLabel = "Chunk Position", valueLabel = "Structure")]
    [SerializeField] Dictionary<Vector2Int, ChunkGameObject> fixedStructures = new();

    [SerializeField] List<Structure3x3> structures = new();

    public Chunk Get(Vector2Int chunkPos) {
        var fixedChunk = this.fixedStructures.GetValueOrDefault(chunkPos);
        if (fixedChunk != null) {
            var chunk = fixedChunk.chunk.Clone();
            chunk.position = chunkPos;
            return chunk;
        }

        foreach (var structure in this.structures) {
            var structureChunk = structure.Get(chunkPos);
            if (structureChunk is null) continue;
            else return structureChunk;
        }

        return null;
    }
    public static Structures s_instance { get; private set; }

    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }
}