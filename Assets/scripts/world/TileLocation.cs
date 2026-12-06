
using System;
using UnityEngine;

public struct TileLocation {
    public readonly Chunk chunk;
    public readonly Chunk.TileChunkPos positionInChunk;
    public readonly Vector2Int tilePositionInWorld;
    public readonly bool isBackground;

    public TileLocation(Chunk chunk, Chunk.TileChunkPos tileChunkPos, Vector2Int worldTilePos, bool isBackground) {
        this.chunk = chunk;
        this.positionInChunk = tileChunkPos;
        this.tilePositionInWorld = worldTilePos;
        this.isBackground = isBackground;
    }

    public readonly bool TryResolve(out byte tile) {
        tile = default;
        try {
            tile = this.chunk.GetTile(this.positionInChunk, this.isBackground);
            return true;
        }
        catch (NullReferenceException) {
            return false;
        }
    }

    public bool TryPut(byte tile, bool updateNeighbours = false) {
        try {
            this.chunk.PutTile(this, tile, this.isBackground, updateNeighbours);
            return true;
        }
        catch (NullReferenceException) {
            Debug.Log($"failed to place tile at: {this.tilePositionInWorld}, tile id: {tile}");
            return false;
        }
    }

    public readonly TileLocation AsBackground() {
        return new(this.chunk, this.positionInChunk, this.tilePositionInWorld, isBackground: true);
    }
    public readonly TileLocation AsForeground() {
        return new(this.chunk, this.positionInChunk, this.tilePositionInWorld, isBackground: false);
    }

    public readonly bool IsSameLocation(TileLocation other) {
        return (
            other.chunk == this.chunk &&
            other.positionInChunk == this.positionInChunk
        );
    }
}