
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlaceTileVerifier : MonoBehaviour {

    public static InvResult CanSpendResourcesForTile(Inventory testInventory, int tileToPlaceIdx) {
        if (PlayerData.s_instance.isSandboxMode) {
            return InvResult.SUCCESS;
        }

        var TILE_MANAGER = TileManager.s_instance;
        var ITEM_DATA = GlobalItemInfo.s_instance;

        var tileEntry = TILE_MANAGER.GetEntry((byte)tileToPlaceIdx);

        var newTileRequirements = tileEntry.contents;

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

        var TILE_MANAGER = TileManager.s_instance;
        var ITEM_DATA = GlobalItemInfo.s_instance;

        var tileEntry = TILE_MANAGER.GetEntry((byte)tileToRemove);

        var originalTileContents = tileEntry.contents;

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
        return TileManager.s_instance.entries[tileId].placeable;
    }
}