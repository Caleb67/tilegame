
using System;
using Unity.Netcode;

[Serializable]
public struct Item : INetworkSerializable {
    public int id;
    public uint count;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter {
        serializer.SerializeValue(ref this.id);
        serializer.SerializeValue(ref this.count);
    }
}