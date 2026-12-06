
using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

[Serializable]
public class PlayerInfo : INetworkSerializable {
    public Vector2 playerPositon = new();

    public String playerName;

    public Inventory inventory = new();

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter {

        serializer.SerializeValue(ref this.playerPositon);

        var name = new FixedString32Bytes(this.playerName);

        serializer.SerializeValue(ref name);

        var (invMetadata, invContents) = this.inventory.AsNetworkSerializable();
        serializer.SerializeValue(ref invMetadata);
        serializer.SerializeValue(ref invContents);

        if (serializer.IsReader) {
            this.inventory.ReplaceWith(
                Inventory.FromNetworkSerializable(
                    invMetadata, invContents
                )
            );
            this.playerName = name.ToString();
        }
    }

    public override bool Equals(object obj) {
        if (obj is null) return false;
        if (obj is not PlayerInfo other) return false;

        return other.playerName == this.playerName
            && other.playerPositon == this.playerPositon
            && other.inventory == this.inventory;
    }

    public override int GetHashCode() {
        return (
            this.playerName,
            this.playerPositon,
            this.inventory
        ).GetHashCode();
    }

}