
using System.Linq;
using UnityEngine;

public class SwimInWater : MonoBehaviour {
    [SerializeField] Grid grid;
    [SerializeField] GlobalTileInfo globalTileInfo;

    [SerializeField] SpriteRenderer waterFoam;
    [SerializeField] PlayerController playerController;

    [SerializeField] SpriteMask waterEffectsMaskPrefab;
    [SerializeField] int maskShapeTileId;

    public void OnDestroy() {
        foreach (var mask in this.spriteMasks) {
            Destroy(mask);
        }
    }

    SpriteMask[] spriteMasks = new SpriteMask[9];

    void Start() {
        foreach (var idx in Enumerable.Range(0, 9)) {
            var mask = Instantiate(this.waterEffectsMaskPrefab, new Vector3(0, 0, 0), Quaternion.identity);
            mask.maskSource = SpriteMask.MaskSource.Sprite;
            mask.gameObject.SetActive(false);
            this.spriteMasks[idx] = mask;
        }
        this.grid = FindAnyObjectByType<WorldGridTag>().GetComponent<Grid>();
    }

    void Update() {
        if (!GameData.isClientOrHost) return;

        var isInWater = IsInWater();
        this.waterFoam.enabled = isInWater;
        this.playerController.SetSwimming(isInWater);

        MaskLand();
    }

    bool IsInWater() {
        var editor = ClientChunkManager.s_instance.chunkEditor;
        var gridPosition = this.grid.WorldToCell(this.transform.position);
        var (success, playerTilePosition) = editor.GetTileLocation(
            (Vector2Int)gridPosition,
            isBackground: true
        );
        if (!success) {
            Debug.Log("not currently standing on a chunk?");
            return false;
        }

        success = playerTilePosition.TryResolve(
            out var tile
        );
        if (!success) {
            Debug.Log("can't resolve player tile location");
            return false;
        }

        if (tile == this.globalTileInfo.backgroundEmptyID) {
            return true;
        }
        else return false;
    }

    void MaskLand() {
        var locations = GetAllTilesAround();

        var idx = 0;
        while (idx < locations.Count()) {
            var location = locations[idx];
            var success = location.TryResolve(
                out var tile
            );
            if (!success) {
                Debug.Log("can't resolve mask tile location");
                return;
            }

            var mask = this.spriteMasks[idx];

            var worldPosition = this.grid.CellToWorld((Vector3Int)location.tilePositionInWorld);
            mask.transform.position = worldPosition;
            mask.transform.position += new Vector3(0.5f, 0.5f);
            mask.sprite = this.globalTileInfo.GetSpriteForTile(this.maskShapeTileId);

            if (tile == this.globalTileInfo.backgroundEmptyID) {
                mask.gameObject.SetActive(false);
            }
            else mask.gameObject.SetActive(true);

            idx += 1;
        }
    }
    TileLocation[] GetAllTilesAround() {
        var editor = ClientChunkManager.s_instance.chunkEditor;
        var gridPosition = (Vector2Int)this.grid.WorldToCell(this.transform.position);
        var success = editor.TryGetTileLocations(
            gridPosition + new Vector2Int(-1, -1),
            width: 3, height: 3,
            isBackground: true,
            out var positionsAroundPlayer
        );
        if (!success) return new TileLocation[0];
        else return positionsAroundPlayer;
    }
}
