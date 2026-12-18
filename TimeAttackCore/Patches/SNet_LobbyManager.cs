using GameData;
using Globals;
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
    public static Data.ExpeditionData? forceExpData;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RundownManager), nameof(RundownManager.MasterSelectActiveExpedition))]
    public static void Prefix(
        ref eRundownKey type,
        ref eRundownTier tier,
        ref int expIndex,
        ref string customRundownKey,
        ref uint customRundownID
        )
    {
        Plugin.L.LogError("TRIGGERED MASTER SELECT ACTIVE EXPEDITION");
        if (forceExpData.HasValue)
        {
            Global.RundownIdToLoad = forceExpData.Value.rundown_id;
            type = eRundownKey.Local;
            tier = (eRundownTier)forceExpData.Value.tier;
            expIndex = forceExpData.Value.index;
            customRundownKey = "";
            customRundownID = forceExpData.Value.rundown_id;
        }
    }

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
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RundownManager), nameof(RundownManager.SetActiveExpedition))]
    public static void SetActiveExp(ref pActiveExpedition expPackage)
    {
        if (forceExpData.HasValue && SNet.IsMaster)
        {
            if (forceExpData.Value.seed != 0)
                expPackage.sessionSeed = forceExpData.Value.seed;
        }
    }
}
