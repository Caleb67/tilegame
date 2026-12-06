
using Unity.Netcode;
using UnityEngine;

public class PlayerChunkLoader : NetworkBehaviour {
    [SerializeField] public PlayerPosition position;

    public NetworkVariable<Vector2Int> prevChunkPos { get; private set; } = new(value: new(0, 0),
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );
    public NetworkVariable<Vector2Int> curChunkPos { get; private set; } = new(value: new(0, 0),
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Owner
            );

    public Chunk[] chunks;

    public bool hasLoadedFirstChunks = false;

    public void SetCurChunkPos(Vector2Int chunkPos) {
        this.prevChunkPos.Value = this.curChunkPos.Value;
        this.curChunkPos.Value = chunkPos;
    }

    public bool IsAtDifferentChunkPos() {
        return this.curChunkPos.Value != this.prevChunkPos.Value;
    }

    public override void OnNetworkSpawn() {
        if (this.IsServer) OnServersideSpawn();
        if (this.IsOwner) OnClientsideSpawn();
        base.OnNetworkSpawn();
    }

    void OnClientsideSpawn() {
        var clientChunkManager = ClientChunkManager.s_instance;
        clientChunkManager.player = this;
        clientChunkManager.BaseTick();

        //ClientFetchChunks(new(0,0), new(0,0)); // TODO REPLACE WITH ACTUAL POSITION

        this.position.chunkPos.OnValueChanged += ClientFetchChunks;
    }
    void OnServersideSpawn() {
        var serverChunkManager = ServerChunkManager.s_instance;
        if (!serverChunkManager.players.Contains(this)) {
            serverChunkManager.players.Add(this);
            serverChunkManager.BaseTick();
        }
    }

    void Update() {
        if (!this.IsSpawned) return;
        if (!this.IsOwner) return;

        if (!this.hasLoadedFirstChunks) {
            this.hasLoadedFirstChunks = true;
            ClientFetchChunks(this.curChunkPos.Value, this.curChunkPos.Value);
        }
        //ClientFetchChunks();
    }

    public void ClientFetchChunks(Vector2Int prevPos, Vector2Int newPos) {
        //SendModifiedChunks(this.chunks);

        SetCurChunkPos(this.curChunkPos.Value);
        RequestServerChunksAroundRpc();
    }

    [Rpc(SendTo.Authority)]
    public void RequestServerChunksAroundRpc() {
        var serverChunkManager = ServerChunkManager.s_instance;
        if (!serverChunkManager.players.Contains(this)) {
            serverChunkManager.players.Add(this);
            serverChunkManager.BaseTick();
        }
        var curChunkPos = this.position.chunkPos.Value;
        var chunks = serverChunkManager.GetChunksLoadAround(curChunkPos);

        ReceiveChunksAroundRpc(chunks);
    }

    [Rpc(SendTo.Authority)]
    public void SendModifiedChunksRpc(Chunk[] chunks) {
        //ServerChunkManager.s_instance.AcceptChunks(chunks);
    }

    [Rpc(SendTo.Owner)]
    public void ReceiveChunksAroundRpc(Chunk[] chunks) {
        var clientChunkManager = ClientChunkManager.s_instance;
        clientChunkManager.LoadChunks(chunks);
    }
}