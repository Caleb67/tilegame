
using Unity.Netcode;
using UnityEngine;

public class PlaceIndicator : NetworkBehaviour {
    [Header("UI")]
    [SerializeField] SpriteRenderer tilePreview;
    [SerializeField] SpriteRenderer tilePreviewIndicator;
    [Space(5)]
    [SerializeField] Color backgroundIndicatorColor;
    [SerializeField] Color foregroundIndicatorColor;

    PlaceTile cursor;

    public override void OnNetworkSpawn() {
        this.cursor = GetComponent<PlaceTile>();
        base.OnNetworkSpawn();
    }

    void Update() {
        if (!this.IsSpawned) return;

        VisibleStuff();

        if (!this.IsOwner) return;

        var canShowPreview = !UIManager.IsMouseOverUI();
        this.tilePreview.gameObject.SetActive(canShowPreview);
    }

    void VisibleStuff() {
        SetPreviewIndicator();

        this.transform.position = this.cursor.cursorPosition.Value;

        this.tilePreview.sprite =
            GlobalTileInfo.s_instance.GetSpriteForTile(this.cursor.index.Value);
    }

    void SetPreviewIndicator() {
        this.tilePreviewIndicator.color =
            this.cursor.isBackground.Value
            ? this.backgroundIndicatorColor
            : this.foregroundIndicatorColor;
    }

    Vector3 GetMouseWorld() {
        var mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 0 - Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mouseScreenPos);
    }

}