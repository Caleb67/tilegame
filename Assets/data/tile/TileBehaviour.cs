
using System.Collections;
using UnityEngine;


public class TileBehaviour : ScriptableObject {
    public virtual void OnPlaced(TileLocation tileLocation) { }
    public virtual void OnDestroyed(TileLocation tileLocation) { }
    public virtual void OnUpdated(TileLocation tileLocation) { }
    public virtual void OnRandomlyTick(TileLocation tileLocation) { }

    public virtual IEnumerator Ticker() { return null; }

    public virtual void QuitTicking() { }


    public static void PerformOnPlace(TileLocation location, byte tileToPut) {
        if (!location.chunk.canPerformBehaviours) return;

        var TILE_MANAGER = TileManager.s_instance;
        var tileEntry = TILE_MANAGER.entries[tileToPut];

        if (tileEntry.behaviour != null) {
            tileEntry.behaviour.OnPlaced(location);
        }
    }
    public static void PerformOnDestroy(TileLocation location, byte tileToDestroy) {
        if (!location.chunk.canPerformBehaviours) return;

        var TILE_MANAGER = TileManager.s_instance;
        var tileEntry = TILE_MANAGER.entries[tileToDestroy];

        if (tileEntry.behaviour != null) {
            tileEntry.behaviour.OnDestroyed(location);
        }
    }
    public static void PerformOnRandomlyTick(TileLocation location, byte tileToTick) {
        if (!GameData.isServer) return;
        if (!location.chunk.canPerformBehaviours) return;

        var TILE_MANAGER = TileManager.s_instance;
        var tileEntry = TILE_MANAGER.entries[tileToTick];

        if (tileEntry.behaviour != null) {
            tileEntry.behaviour.OnRandomlyTick(location);
        }
    }
    public static void UpdateNeighbours(TileLocation location) {
        if (!GameData.isServer) return;
        if (!location.chunk.canPerformBehaviours) return;


        var TILE_MANAGER = TileManager.s_instance;

        var positions = new[]{
            Vector2Int.up, Vector2Int.down,
            Vector2Int.left, Vector2Int.right
        };

        var editor = ServerChunkManager.s_instance.chunkEditor;
        foreach (var relativePos in positions) {
            var (success, neighbourLocation) = editor.GetTileLocation(
                location.tilePositionInWorld + relativePos,
                location.isBackground
            );
            if (!success) continue;

            success = neighbourLocation.TryResolve(
                out byte neighbourTile
            );
            if (!success) continue;

            var neighbourEntry = TILE_MANAGER.GetEntry(neighbourTile);

            if (neighbourEntry.behaviour != null) {
                neighbourEntry.behaviour.OnUpdated(
                    neighbourLocation
                );
            }
        }
    }

}