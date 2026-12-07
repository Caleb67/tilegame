using Unity.Netcode;
using UnityEngine;

public class PlayerPosition : NetworkBehaviour {
    [SerializeField] Grid grid;

    public NetworkVariable<Vector2Int> chunkPos { get; private set; } = new(value: new(0, 0),
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );
    public NetworkVariable<Vector2Int> worldTilePos { get; private set; } = new(value: new(0, 0),
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );

    void Start() {
        this.grid = FindAnyObjectByType<WorldGridTag>().GetComponent<Grid>();
        if (this.IsOwner) FindAnyObjectByType<Coordinates>().SetPlayer(this);
    }

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();
    }

    void LateUpdate() {
        if (!this.IsSpawned) return;
        if (!this.IsOwner) return;
        var pos = this.transform.position;

        this.worldTilePos.Value = (Vector2Int)this.grid.WorldToCell(pos);

        var calculatedChunkPos = CalculateChunkPos(this.worldTilePos.Value);

        if (calculatedChunkPos != this.chunkPos.Value) {
            this.chunkPos.Value = calculatedChunkPos;
        }
    }

    void FromTransform() {

    }
    static Vector2Int CalculateChunkPos(Vector2Int worldTilePos) {
        return new Vector2Int(
            (int)Mathf.Floor(worldTilePos.x / (float)Chunk.CHUNK_SIZE),
            (int)Mathf.Floor(worldTilePos.y / (float)Chunk.CHUNK_SIZE)
        );
    }
}