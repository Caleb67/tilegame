
using System;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

[Serializable]
public class Chunk : INetworkSerializable {
    public const int CHUNK_SIZE = 8;

    [SerializeField]
    public byte[] foregroundData = new byte[CHUNK_SIZE * CHUNK_SIZE];

    [field: SerializeField]
    public byte[] backgroundData = new byte[CHUNK_SIZE * CHUNK_SIZE];

    [SerializeField]
    public Vector2Int position;

    [NonSerialized]
    public bool isDirty;
    [NonSerialized]
    public bool isModified;

    [field: NonSerialized]
    public bool isUnchanged { get; private set; } = true;

    [NonSerialized]
    public bool canPerformBehaviours;

    [NonSerialized]
    public Color32 tintColor = Color.white;

    public Chunk() {
        this.position = new(0, 0);
        this.isDirty = false;
        this.canPerformBehaviours = false;
    }

    public Chunk(Vector2Int position) {
        this.position = position;
    }

    public record TileChunkPos {
        public readonly int x;
        public readonly int y;
        public TileChunkPos(int x, int y) {
            Assert.IsTrue(x is >= 0 and < CHUNK_SIZE);
            Assert.IsTrue(y is >= 0 and < CHUNK_SIZE);
            this.x = x;
            this.y = y;
        }

        public TileChunkPos(Vector2Int posInChunk)
                : this(posInChunk.x, posInChunk.y) { }

        public Vector3Int ToVector() {
            return new(this.x, this.y);
        }
    }

    public void MarkRequiresSave() {
        this.isUnchanged = false;
    }

    public bool MustSave() => !this.isUnchanged;

    public byte GetTile(TileChunkPos posInChunk, bool isBackground) {
        Func<TileChunkPos, byte> getData = isBackground
            ? GetBackgroundData
            : GetForegroundData;
        return getData(posInChunk);
    }

    public void PutTile(TileLocation location, byte idToPut, bool isBackground, bool updateNeighbours = false) {
        var original = GetTile(location.positionInChunk, isBackground);

        Action<TileChunkPos, byte> setData = isBackground
            ? SetBackgroundData
            : SetForegroundData;

        setData(location.positionInChunk, idToPut);

        this.isModified = true;
        MarkRequiresSave();

        TileBehaviour.PerformOnDestroy(
            location, original
        );
        TileBehaviour.PerformOnPlace(
            location, idToPut
        );

        if (updateNeighbours) {
            TileBehaviour.UpdateNeighbours(
                location
            );
        }
    }

    public Chunk ReplaceWith(Chunk other) {
        Assert.IsTrue(other.position == this.position);
        this.backgroundData = other.backgroundData;
        this.foregroundData = other.foregroundData;
        this.isUnchanged = other.isUnchanged;
        return this;
    }

    byte GetForegroundData(TileChunkPos pos) {
        return this.foregroundData[pos.x + (CHUNK_SIZE * pos.y)];
    }
    byte GetBackgroundData(TileChunkPos pos) {
        return this.backgroundData[pos.x + (CHUNK_SIZE * pos.y)];
    }

    void SetForegroundData(TileChunkPos pos, byte data) {
        this.foregroundData[pos.x + (CHUNK_SIZE * pos.y)] = data;
    }
    void SetBackgroundData(TileChunkPos pos, byte data) {
        this.backgroundData[pos.x + (CHUNK_SIZE * pos.y)] = data;
    }

    /// <summary>
    /// chunk comparison based on chunk positions
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public bool FastEquals(object obj) {
        if (obj is null) return false;
        if (obj is not Chunk other) return false;
        return other.position == this.position;
    }

    public Chunk Clone() {
        return new Chunk {
            position = this.position,
            isUnchanged = this.isUnchanged,
            foregroundData = (byte[])this.foregroundData.Clone(),
            backgroundData = (byte[])this.backgroundData.Clone()
        };
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter {
        serializer.SerializeValue(ref this.position);
        serializer.SerializeValue(ref this.backgroundData);
        serializer.SerializeValue(ref this.foregroundData);
        serializer.SerializeValue(ref this.tintColor);
    }

    public override int GetHashCode() {
        return (this.position, this.backgroundData, this.foregroundData)
            .GetHashCode();
    }

    public override bool Equals(object obj) {
        if (obj is null) return false;
        if (obj is not Chunk other) return false;

        if (other.position != this.position) return false;
        if (!other.backgroundData.SequenceEqual(this.backgroundData)) return false;
        if (!other.foregroundData.SequenceEqual(this.foregroundData)) return false;
        return true;
    }

}