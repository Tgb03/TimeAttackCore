using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TimeAttackCore.ServerUpdates;
using TimeAttackCore.UI;

namespace TimeAttackCore.LobbySync;

internal class LobbySync
{
    protected struct TimerStruct
    {
        public long? starts_at_ms;
        public long? ends_at_ms;
        public eRoundPhase roundPhase;
    }

    private static bool initialized = false;
    private static LeaderboardHandle leaderboardHandler;

    public static void Initialize()
    {
        if (initialized) return;
        initialized = true;

        leaderboardHandler = new LeaderboardHandle();

        GTFO.API.NetworkAPI.RegisterFreeSizedEvent(
               "LeaderboardRender", 
               (id, leaderboard) => leaderboardHandler.RenderLeaderboard(LeaderboardRender.Deserialize(leaderboard))
           );
        GTFO.API.NetworkAPI.RegisterEvent(
                "TIMER",
                (ulong id, TimerStruct data) => RenderTimerUI.SetUnixTarget(data.starts_at_ms, data.ends_at_ms, data.roundPhase)
            );
    }

    public static List<SNet_Player> GetPlayers()
    {
        List<SNet_Player> result = [];

        foreach (var player in SNet.Lobby.Players)
        {
            if (player != SNet.LocalPlayer)
            {
                result.Add(player);
            }
        }

        return result;
    }

    public static void SendLeaderboardRender(LeaderboardRender render) {
        if (SNet.IsInLobby && SNet.IsMaster)
        {
            byte[] serialized = render.Serialize();
            GTFO.API.NetworkAPI.InvokeFreeSizedEvent("LeaderboardRender", serialized, GetPlayers());
        }
    }

    public static void SendTimer(long? starts_at_ms, long? ends_at_ms, eRoundPhase roundPhase)
    {
        if (SNet.IsInLobby && SNet.IsMaster)
            GTFO.API.NetworkAPI.InvokeEvent("TIMER", new TimerStruct { starts_at_ms = starts_at_ms, roundPhase = roundPhase, ends_at_ms = ends_at_ms }, GetPlayers());
    }
}
