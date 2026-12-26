using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChunkRenderer : MonoBehaviour {
    [SerializeField] Tilemap foregroundTiles;
    [SerializeField] Tilemap backgroundTiles;

    public Chunk chunk;

    public bool isDirty { get; private set; } = true;
    public void MarkDirty() { this.isDirty = true; }

    public const string FOREGROUND_IDS = "_ForegroundIds";
    public const string BACKGROUND_IDS = "_BackgroundIds";

    public static ChunkRenderer Create(ChunkRenderer basePrefab, Chunk chunk) {
        var clientChunkManager = ClientChunkManager.s_instance;
        var chunkGrid = clientChunkManager.chunkGrid;
        var parent = chunkGrid.transform;

        var worldPos = chunkGrid.CellToWorld((Vector3Int)chunk.position);

        var _this = Instantiate(basePrefab, worldPos, Quaternion.identity, parent);
        _this.chunk = chunk;

        return _this;
    }

    public void RenderUpdate() {
        if (!this.isDirty) return;
        this.isDirty = false;
        DrawChunkTiles();
    }

    void DrawChunkTiles() {
        var bounds = new BoundsInt(
            new(0, 0),
            new(Chunk.CHUNK_SIZE, Chunk.CHUNK_SIZE, 1)
        );
        Debug.Log("drew a chunk");

        var backgroundTiles = this.chunk.foregroundData
            .Select(
                (tileId, idx) => {
                    var entry = TileManager.s_instance
                        .entries[tileId];

                    int x = idx % Chunk.CHUNK_SIZE;
                    int y = idx / Chunk.CHUNK_SIZE;
                    return new TileChangeData() {
                        position = new(x, y),
                        tile = entry.tile,
                        color = Color.Lerp(
                            Color.white,
                            this.chunk.tintColor,
                            entry.tintStrength
                        ),
                        transform = Matrix4x4.identity
                    };
                }
            )
            .ToArray();
        var foregroundTiles = this.chunk.backgroundData
            .Select(
                (tileId, idx) => {
                    var entry = TileManager.s_instance
                        .entries[tileId];

                    int x = idx % Chunk.CHUNK_SIZE;
                    int y = idx / Chunk.CHUNK_SIZE;
                    return new TileChangeData() {
                        position = new(x, y),
                        tile = entry.tile,
                        color = Color.Lerp(
                            Color.white,
                            this.chunk.tintColor,
                            entry.tintStrength
                        ),
                        transform = Matrix4x4.identity
                    };
                }
            )
            .ToArray();

        this.foregroundTiles.SetTiles(backgroundTiles, true);

        this.backgroundTiles.SetTiles(foregroundTiles, true);
    }
}