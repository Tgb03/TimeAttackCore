using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TimeAttackCore.ServerUpdates;
using UnityEngine;

namespace TimeAttackCore.LobbySync;

internal class Reconnect
{
    private static int reconnectAttempts = 0;

    public static void Initialize()
    {
        ApiClient.OnConnect += () => { reconnectAttempts = 0; };
        ApiClient.OnDisconnect += () => ReconnectTry();
    }

    public static void ReconnectTry()
    {
        if (reconnectAttempts > 0 || ApiClient.ApiInstance.IsOpen || !SNet.IsMaster) return;
        reconnectAttempts++;

        _ = Plugin.Api.JoinAsync(TimeAttackConfig.GetLogin(), HandlerList.Handle);
    }
}
