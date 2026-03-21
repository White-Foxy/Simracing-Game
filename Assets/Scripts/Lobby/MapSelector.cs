using UnityEngine;
using Unity.Netcode;
using TMPro;
using System.Collections.Generic;

public class MapSelector : NetworkBehaviour
{
    public TMP_Dropdown mapDropdown;

    private NetworkVariable<int> selectedMap = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    string[] mapNames = { "Forest", "City" };

    public override void OnNetworkSpawn()
{
    selectedMap.OnValueChanged += OnMapChanged;

    mapDropdown.ClearOptions();
    mapDropdown.AddOptions(new List<string>(mapNames));
    mapDropdown.value = selectedMap.Value;

    mapDropdown.interactable = IsHost;
    mapDropdown.onValueChanged.AddListener(OnDropdownChanged);
}

    void OnDropdownChanged(int index)
    {
        if (IsHost && IsSpawned)
        {
            SetMapServerRpc(index);
        }
    }

    [ServerRpc]
    void SetMapServerRpc(int index)
    {
        selectedMap.Value = index;
    }

    void OnMapChanged(int oldVal, int newVal)
    {
        mapDropdown.value = newVal;
    }

    public string GetSelectedMap()
    {
        return mapNames[selectedMap.Value];
    }
}