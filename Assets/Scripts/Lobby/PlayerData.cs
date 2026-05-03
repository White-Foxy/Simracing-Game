using Unity.Netcode;
using Unity.Collections;
using System;

public struct PlayerData : INetworkSerializable, IEquatable<PlayerData>
{
    public ulong clientId;
    public FixedString64Bytes playerName;
    public FixedString64Bytes selectedCar;
    public bool isReady;
    public float colorR;
    public float colorG;
    public float colorB;
    public float color2R;
    public float color2G;
    public float color2B;
    public bool colorsSet;  // ← NEU: true sobald Farben vom Client gesendet wurden

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref clientId);
        serializer.SerializeValue(ref playerName);
        serializer.SerializeValue(ref selectedCar);
        serializer.SerializeValue(ref isReady);
        serializer.SerializeValue(ref colorR);
        serializer.SerializeValue(ref colorG);
        serializer.SerializeValue(ref colorB);
        serializer.SerializeValue(ref color2R);
        serializer.SerializeValue(ref color2G);
        serializer.SerializeValue(ref color2B);
        serializer.SerializeValue(ref colorsSet);
    }

    public bool Equals(PlayerData other)
    {
        return clientId == other.clientId &&
               playerName == other.playerName &&
               selectedCar == other.selectedCar &&
               isReady == other.isReady &&
               colorR == other.colorR &&
               colorG == other.colorG &&
               colorB == other.colorB &&
               color2R == other.color2R &&
               color2G == other.color2G &&
               color2B == other.color2B &&
               colorsSet == other.colorsSet;
    }
}