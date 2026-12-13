using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Player;
using SNetwork;
using TimeAttackCore.Data;
using TimeAttackCore.LobbySync;
using TimeAttackCore.UI;

namespace TimeAttackCore.Patches;

[HarmonyPatch]
internal class SNet_SyncManager_Patches
{
    private static LeaderboardRender render;

    public static void SetLeaderboard(LeaderboardRender render)
    {
        SNet_SyncManager_Patches.render = render;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(SNet_SyncManager), nameof(SNet_SyncManager.OnPlayerJoinedSessionHub))]
    private static void Postfix(SNet_Player player)
    {
        (long? first, long? second, eRoundPhase phase) = RenderTimerUI.GetTimeState();
        LobbySync.LobbySync.SendTimer(first, second, phase);
        LobbySync.LobbySync.SendLeaderboardRender(render);
    } 
}
