
using Unity.Netcode;

public record NetworkInventoryData : INetworkSerializable {
    public uint capacityUnits;
    public uint occupiedUnits;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter {
        serializer.SerializeValue(ref this.capacityUnits);
        serializer.SerializeValue(ref this.occupiedUnits);
    }
}