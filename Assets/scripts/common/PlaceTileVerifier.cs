
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlaceTileVerifier : MonoBehaviour {

    public static InvResult CanSpendResourcesForTile(Inventory testInventory, int tileToPlaceIdx) {
        if (PlayerData.s_instance.isSandboxMode) {
            return InvResult.SUCCESS;
        }

        var ITEM_DATA = GlobalItemInfo.s_instance;

        var TILE_ITEM_CONTENTS = ITEM_DATA.tileItemContents;

        var newTileRequirements = TILE_ITEM_CONTENTS.GetValueOrDefault(
            tileToPlaceIdx,
            GlobalItemInfo.TileItemContents.NONE
        );


        var noEssence = newTileRequirements.essence == ITEM_DATA.noEssenceValue;
        if (!noEssence) {
            var essenceItem = ITEM_DATA.GetEssence(newTileRequirements.essence);
            if (essenceItem is null) {
                Debug.LogError($"Essence {newTileRequirements.essence} does not have an associated item!");
                return InvResult.NO_ESSENCE;
            }

            if (!testInventory.Has(essenceItem.Value.id)) {
                return InvResult.NO_ESSENCE;
            }
        }


        var result = newTileRequirements.items
            .Where(
                (item) => testInventory.TryTake(item)
            );
        if (result.Count() != newTileRequirements.items.Count) {
            return InvResult.NO_ITEMS;
        }

        return InvResult.SUCCESS;
    }

    public static InvResult CanObtainResourcesFromTile(Inventory testInventory, byte tileToRemove) {
        if (PlayerData.s_instance.isSandboxMode) {
            return InvResult.SUCCESS;
        }

        var TILE_ITEM_CONTENTS = GlobalItemInfo.s_instance.tileItemContents;

        var originalTileContents = TILE_ITEM_CONTENTS.GetValueOrDefault(
            tileToRemove,
            GlobalItemInfo.TileItemContents.NONE
        );

        var result = originalTileContents.items
            .Where(
                (item) => testInventory.TryPut(item)
            );
        if (result.Count() != originalTileContents.items.Count) {
            return InvResult.NO_SPACE;
        }

        return InvResult.SUCCESS;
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