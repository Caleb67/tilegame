
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class PlaceTileVerifier : MonoBehaviour {

    public static bool CanSpendResourcesForTile(Inventory testInventory, int tileToPlaceIdx) {
        if (PlayerData.s_instance.isSandboxMode) return true;

        var TILE_ITEM_CONTENTS = GlobalItemInfo.s_instance.tileItemContents;

        var newTileRequirements = TILE_ITEM_CONTENTS.GetValueOrDefault(
            tileToPlaceIdx,
            GlobalItemInfo.TileItemContents.NONE
        );

        var result = newTileRequirements.items
            .Select(item => new {
                item = item,
                definition = GlobalItemInfo.s_instance.itemDefinitions[item.id]
            })
            .Where(
                (item) => testInventory.TryTake(item.item, item.definition)
            );
        if (result.Count() != newTileRequirements.items.Count) {

            return false;
        }

        return true;
    }

    public static bool CanObtainResourcesFromTile(Inventory testInventory, byte tileToRemove) {
        if (PlayerData.s_instance.isSandboxMode) return true;

        var TILE_ITEM_CONTENTS = GlobalItemInfo.s_instance.tileItemContents;

        var originalTileContents = TILE_ITEM_CONTENTS.GetValueOrDefault(
            tileToRemove,
            GlobalItemInfo.TileItemContents.NONE
        );

        var result = originalTileContents.items
            .Select(item => new {
                item = item,
                definition = GlobalItemInfo.s_instance.itemDefinitions[item.id]
            })
            .Where(
                (item) => testInventory.TryPut(item.item, item.definition)
            );
        if (result.Count() != originalTileContents.items.Count) {
            //this.errorPrompt.ShouldShow(this.notEnoughInventorySpace);
            return false;
        }

        return true;
    }

    public static bool IsValidForPlacement(byte tileId) {
        var placeableStartID = GlobalTileInfo.s_instance.placeablesStartID;
        var placeableEndID = GlobalTileInfo.s_instance.placeablesEndID;
        if (
            tileId < placeableStartID ||
            tileId > placeableEndID
        ) {
            return false;
        }
        return true;
    }
}