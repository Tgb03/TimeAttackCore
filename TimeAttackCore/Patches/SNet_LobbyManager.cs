using GameData;
using HarmonyLib;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TimeAttackCore.LobbySync;
using TimeAttackCore.ServerUpdates;
using TimeAttackCore.UI;

namespace TimeAttackCore.Patches;

[HarmonyPatch]
internal class RundownManager_Patch
{
    public static int? forceSeed = null;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(RundownManager), nameof(RundownManager.MasterSelectActiveExpedition))]
    public static void Postfix()
    {
        if (!SNet.IsMaster && ApiClient.GetIsConnected()) { 
            _ = ApiClient.ApiInstance.CloseAsync();
        }

        if (SNet.IsMaster && !ApiClient.GetIsConnected())
        {
            _ = Plugin.Api.JoinAsync(TimeAttackConfig.GetLogin(), HandlerList.Handle);
        }

        if (!SNet.IsMaster)
        {
            JoinGame.SetVisible(false);
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RundownManager), nameof(RundownManager.SetActiveExpedition))]
    public static void SetActiveExp(ref pActiveExpedition expPackage)
    {
        if (forceSeed.HasValue && forceSeed.Value != 0 && SNet.IsMaster)
            expPackage.sessionSeed = forceSeed.Value;
    }
}
