using Unity.Netcode;
using Unity.Collections;
using System;

public struct PlayerData : INetworkSerializable, IEquatable<PlayerData>
{
    public ulong clientId;
    public FixedString64Bytes playerName;
    public bool isReady;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref clientId);
        serializer.SerializeValue(ref playerName);
        serializer.SerializeValue(ref isReady);
    }

    public bool Equals(PlayerData other)
    {
        return clientId == other.clientId &&
               playerName == other.playerName &&
               isReady == other.isReady;
    }
}