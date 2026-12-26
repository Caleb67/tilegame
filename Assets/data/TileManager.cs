
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "New Tile Manager", menuName = "Data/Tile Manager")]
[MovedFrom(true, sourceAssembly: "Assembly-CSharp-Editor")]
public class TileManager : ScriptableObject {
    [Serializable]
    public record TileEntry {
        public String name;
        public TileBase tile;
        [Range(0f, 1f)]
        public float tintStrength;
        public TileExclusivity exclusivity;
        public bool placeable;
        public TileBehaviour behaviour;
        public GlobalItemInfo.TileItemContents contents;

        public void ReplaceWith(TileEntry other) {
            this.name = other.name;
            this.tile = other.tile;
            this.exclusivity = other.exclusivity;
            this.placeable = other.placeable;
            this.behaviour = other.behaviour;
            this.contents = other.contents;
        }
    }

    public List<TileEntry> entries = new();

    public Dictionary<byte, TileEntry> entriesMap
        => this.entries
        .Select((it, idx) => (it, idx))
        .ToDictionary(
            it => (byte)it.idx,
            it => it.it
        );

    public int maxEntries = 256;

    [field: Space(10)]
    [field: SerializeField]
    public byte backgroundEmptyID { get; private set; }
    [field: SerializeField]
    public byte foregroundEmptyID { get; private set; }

    public static TileManager s_instance { get; private set; }

    public bool AddEntry(TileEntry entry) {
        if (this.entries.Count >= this.maxEntries) {
            Debug.LogWarning("cannot add anymore tiles!");
            return false;
        }
        this.entries.Add(entry);
        return true;
    }
    public TileEntry GetEntry(byte tileId) {
        var entry = this.entriesMap.GetValueOrDefault(tileId);
        return entry
            ?? TGDebug.LogErrorAndReturn(
                $"no tile entry for tile id: {tileId}, default to entry 0",
                this.entries.First()
            );
    }

    public int FindPreviousPlaceableIdx(int tileId) {
        while (tileId - 1 != tileId) {
            if (tileId == 0) tileId = this.maxEntries - 1;
            else tileId -= 1;

            if (GetEntry((byte)tileId).placeable) return tileId;
        }

        return TGDebug.LogErrorAndReturn(
            $"not a single placeable tile found",
            0
        );
    }
    public int FindNextPlaceableIdx(int tileId) {
        while (tileId + 1 != tileId) {
            if (tileId == this.maxEntries - 1) tileId = 0;
            else tileId += 1;

            if (GetEntry((byte)tileId).placeable) return tileId;
        }

        return TGDebug.LogErrorAndReturn(
            $"not a single placeable tile found",
            0
        );
    }

    public Sprite GetSpriteForTile(int tileId) {
        var tile = this.entriesMap[(byte)tileId];

        return tile.tile switch {
            Tile t => t.sprite,
            AnimatedTile t => t.m_AnimatedSprites[0],
            _ => TGDebug.LogErrorAndReturn(
                $"not a valid tile to fetch sprite for tile id {tileId}",
                (Sprite)null
            )
        };
    }

    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }
}