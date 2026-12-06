
using UnityEngine;

[CreateAssetMenu(fileName = "GrassBaleTileBehaviour", menuName = "Tile Behaviours/GrassBaleTileBehaviour")]
public class GrassBaleTileBehaviour : TileBehaviour {
    [SerializeField] int idOfEmptyTile;
    [Space(10)]
    [SerializeField] int idOfWaterTile;
    [SerializeField] int idOfGrassTile;
    [Space(5)]
    [SerializeField] int idOfStrawTile;

    [Space(10)]
    [Range(0f, 1f)]
    [SerializeField] float grassChanceEachRandomTick;
    [Range(0f, 1f)]
    [SerializeField] float dryChanceEachRandomTick;

    public override void OnRandomlyTick(TileLocation tileLocation) {
        if (!GameData.isServer) return;
        if (IsDry(tileLocation)) TryDry(tileLocation);
        else TryGrowGrass(tileLocation);
    }

    private void TryGrowGrass(TileLocation tileLocation) {
        if (!ShouldGrowGrass()) return;
        if (!CanGrowGrassAbove(tileLocation)) return;
        tileLocation.AsForeground().TryPut((byte)this.idOfGrassTile);
    }
    private void TryDry(TileLocation tileLocation) {
        if (!ShouldDry()) return;
        tileLocation.TryPut((byte)this.idOfStrawTile);
    }

    private bool IsDry(TileLocation tileLocation) {
        return !TileUtil.AnyNeighboursAre(tileLocation, (byte)this.idOfWaterTile);
    }
    private bool CanGrowGrassAbove(TileLocation tileLocation) {
        if (!tileLocation.isBackground) return false;
        return
            tileLocation.AsForeground().TryResolve(out byte tileAbove) != false
            &&
            tileAbove == (byte)this.idOfEmptyTile;
    }


    System.Random random = new();
    bool ShouldGrowGrass() => this.random.NextDouble() < this.grassChanceEachRandomTick;
    bool ShouldDry() => this.random.NextDouble() < this.dryChanceEachRandomTick;
}