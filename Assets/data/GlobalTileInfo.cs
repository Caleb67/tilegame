using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "GlobalTileInfo", menuName = "Scriptable Objects/GlobalTileInfo")]
[Obsolete("use TileManager instead")]
public class GlobalTileInfo : ScriptableObject {
    [SerializeField] List<TileBase> tiles = new(256);
    [SerializeField] byte backgroundEmptyID;
    [SerializeField] byte foregroundEmptyID;

    [field: SerializeField]
    byte placeablesStartID {
        get; set;
    }

    [field: SerializeField]
    byte placeablesEndID {
        get; set;
    }

    [SerializeField] Dictionary<byte, String> tileNames = new();

    [SerializeField] Dictionary<int, TileBehaviour> tileBehaviours = new();

    [Space(10)]
    [SerializeField] List<int> foregroundExclusiveTiles;
    [SerializeField] List<int> backgroundExclusiveTiles;

    static GlobalTileInfo s_instance { get; set; }

    Sprite GetSpriteForTile(int tileId) {
        var tile = this.tiles[tileId];

        return tile switch {
            Tile t => t.sprite,
            AnimatedTile t => t.m_AnimatedSprites[0],
            _ => throw new ArgumentException($"not a valid tile to fetch sprite for tile id {tileId}")
        };
    }

    void OnEnable() {
        if (s_instance == null) {
            s_instance = this;
        }
    }
}
