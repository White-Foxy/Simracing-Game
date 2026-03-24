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

    void Awake()
    {
        // Awake statt Start damit es früher läuft
        mapDropdown.ClearOptions();
        var options = new List<TMP_Dropdown.OptionData>();
        foreach (string name in mapNames)
            options.Add(new TMP_Dropdown.OptionData(name));
        mapDropdown.AddOptions(options);
        mapDropdown.interactable = false;
        mapDropdown.onValueChanged.AddListener(OnDropdownChanged);
        Debug.Log("MapDropdown befüllt mit " + mapNames.Length + " Maps");
    }

    public override void OnNetworkSpawn()
    {
        selectedMap.OnValueChanged += OnMapChanged;
        mapDropdown.value = selectedMap.Value;
        mapDropdown.interactable = IsHost;
        mapDropdown.RefreshShownValue();
    }

    void OnDropdownChanged(int index)
    {
        if (IsSpawned && IsHost)
            SetMapServerRpc(index);
    }

    [ServerRpc]
    void SetMapServerRpc(int index)
    {
        selectedMap.Value = index;
    }

    void OnMapChanged(int oldVal, int newVal)
    {
        mapDropdown.value = newVal;
        mapDropdown.RefreshShownValue();
    }

    public string GetSelectedMap()
    {
        return mapNames[selectedMap.Value];
    }
}