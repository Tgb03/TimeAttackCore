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

[HarmonyPatch(typeof(RundownManager), nameof(RundownManager.MasterSelectActiveExpedition))]
internal class SNet_LobbyManager_Patch
{
    [HarmonyPostfix]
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
}
