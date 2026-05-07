using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class RaceResultManager : NetworkBehaviour
{
    public static RaceResultManager Instance;

    public struct RaceResult
    {
        public string playerName;
        public float time;
        public int place;
    }

    private List<RaceResult> results = new List<RaceResult>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddResult(ulong clientId, float time)
    {
        if (!IsServer) return;

        string playerName = "Spieler";
        foreach (PlayerData p in LobbyPlayerManager.Instance.GetPlayers())
        {
            if (p.clientId == clientId)
            {
                playerName = p.playerName.ToString();
                break;
            }
        }

        int place = results.Count + 1;
        results.Add(new RaceResult { playerName = playerName, time = time, place = place });

        AddResultClientRpc(place, playerName, time);
    }

    public List<RaceResult> GetResults() => results;

    public void ClearResults()
    {
        results.Clear();
    }

    [ClientRpc]
    void AddResultClientRpc(int place, string playerName, float time)
    {
        // Clients haben AddResult nicht ausgeführt – Liste hier manuell befüllen
        if (!IsServer)
            results.Add(new RaceResult { playerName = playerName, time = time, place = place });
    }

    public override void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}