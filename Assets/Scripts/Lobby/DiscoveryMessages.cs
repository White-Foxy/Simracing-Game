using Mirror;

public struct DiscoveryRequest : NetworkMessage
{
}

public struct DiscoveryResponse : NetworkMessage
{
    public System.Uri uri;
    public string serverName;
}