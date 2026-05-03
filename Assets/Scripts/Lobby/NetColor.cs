// NetColor.cs
using Unity.Netcode;
using UnityEngine;
using System;

public struct NetColor : INetworkSerializable, IEquatable<NetColor>
{
    public float r, g, b;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref r);
        serializer.SerializeValue(ref g);
        serializer.SerializeValue(ref b);
    }

    public bool Equals(NetColor other) => r == other.r && g == other.g && b == other.b;
    public Color ToColor() => new Color(r, g, b);
    public static NetColor FromColor(Color c) => new NetColor { r = c.r, g = c.g, b = c.b };
}