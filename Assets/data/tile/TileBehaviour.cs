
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
        var tileInfo = GlobalTileInfo.s_instance;
        if (!location.chunk.canPerformBehaviours) return;
        if (tileInfo.tileBehaviours.ContainsKey(tileToPut)) {
            tileInfo.tileBehaviours[tileToPut].OnPlaced(
                location
            );
        }
    }
    public static void PerformOnDestroy(TileLocation location, byte tileToDestroy) {
        var tileInfo = GlobalTileInfo.s_instance;
        if (!location.chunk.canPerformBehaviours) return;
        if (tileInfo.tileBehaviours.ContainsKey(tileToDestroy)) {
            tileInfo.tileBehaviours[tileToDestroy].OnDestroyed(
                location
            );
        }
    }
    public static void PerformOnRandomlyTick(TileLocation location, byte tileToTick) {
        if (!GameData.isServer) return;

        var tileInfo = GlobalTileInfo.s_instance;
        if (!location.chunk.canPerformBehaviours) return;
        if (tileInfo.tileBehaviours.ContainsKey(tileToTick)) {
            tileInfo.tileBehaviours[tileToTick].OnRandomlyTick(
                location
            );
        }
    }
    public static void UpdateNeighbours(TileLocation location) {
        if (!GameData.isServer) return;
        if (!location.chunk.canPerformBehaviours) return;

        var tileInfo = GlobalTileInfo.s_instance;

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

            if (tileInfo.tileBehaviours.ContainsKey(neighbourTile)) {
                tileInfo.tileBehaviours[neighbourTile].OnUpdated(
                    new TileLocation()
                );
            }
        }
    }

}