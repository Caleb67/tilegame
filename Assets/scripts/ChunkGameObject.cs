using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using static System.Linq.Enumerable;

public class ChunkGameObject : MonoBehaviour {
    public Chunk chunk;

    [SerializeField] Tilemap backgroundTiles;
    [SerializeField] Tilemap foregroundTiles;

#if UNITY_EDITOR
    [CustomEditor(typeof(ChunkGameObject))]
    public class FillChunkDataFromTilemap : Editor {
        public override void OnInspectorGUI() {
            DrawDefaultInspector();

            ChunkGameObject chunk = (ChunkGameObject)this.target;

            if (GUILayout.Button("Fill Chunk from Tilemap")) {
                FillChunkData(chunk);
            }
            EditorUtility.SetDirty(this.target);
            this.serializedObject.ApplyModifiedProperties();
        }

        void FillChunkData(ChunkGameObject chunk) {
            var bounds = new BoundsInt(
                new(0, 0, 0), new(Chunk.CHUNK_SIZE, Chunk.CHUNK_SIZE, 1)
            );
            TileBase[] backgroundData = new TileBase[Chunk.CHUNK_SIZE * Chunk.CHUNK_SIZE];
            var _ = chunk.backgroundTiles.GetTilesBlockNonAlloc(bounds, backgroundData);

            TileBase[] foregroundData = new TileBase[Chunk.CHUNK_SIZE * Chunk.CHUNK_SIZE];
            _ = chunk.foregroundTiles.GetTilesBlockNonAlloc(bounds, foregroundData);

            var backgroundDataIds = backgroundData.Select(
                tile => (byte)TileManager.s_instance.entries.FindIndex(
                    it => it.tile == tile
                )
            ).ToArray();
            var foregroundDataIds = foregroundData.Select(
                tile => (byte)TileManager.s_instance.entries.FindIndex(
                    it => it.tile == tile
                )
            ).ToArray();

            var lengthToCopy = Math.Min(chunk.chunk.backgroundData.Length, backgroundDataIds.Length);
            Array.Copy(backgroundDataIds, chunk.chunk.backgroundData, lengthToCopy);

            lengthToCopy = Math.Min(chunk.chunk.foregroundData.Length, foregroundDataIds.Length);
            Array.Copy(foregroundDataIds, chunk.chunk.foregroundData, lengthToCopy);
        }

    }
#endif
}