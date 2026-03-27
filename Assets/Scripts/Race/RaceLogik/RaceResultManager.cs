using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class RaceResultManager : NetworkBehaviour
{
    public static RaceResultManager Instance;

    private List<RaceResult> results = new List<RaceResult>();

    public struct RaceResult
    {
        public string playerName;
        public float finishTime;
        public int place;
    }

    void Awake()
    {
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
        results.Add(new RaceResult { playerName = playerName, finishTime = time, place = place });

        AddResultClientRpc(place, playerName, time);
    }

    [ClientRpc]
    void AddResultClientRpc(int place, string playerName, float time)
    {
        RaceUI.Instance?.AddResultEntry(place, playerName, time);
    }
}