using Il2CppInterop.Runtime.Injection;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TimeAttackCore.ServerUpdates;
using TimeAttackCore.UI;
using UnityEngine;

namespace TimeAttackCore.LobbySync;

internal class Reconnect : MonoBehaviour
{
    public Reconnect() { }

    public Reconnect(IntPtr ptr) : base(ptr) { }

    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<RenderTimerUI>();

        ApiClient.OnConnect += () => { reconnectAttempts = int.MaxValue; };
        ApiClient.OnDisconnect += () => { reconnectAttempts = 0; };
    }

    private static int reconnectAttempts = int.MaxValue;
    private int internalTimer = 180;

    public void Update()
    {
        if (internalTimer-- > 0)
            return;
        internalTimer = 180;

        if (reconnectAttempts > 2 || ApiClient.ApiInstance.IsOpen || !SNet.IsMaster) return;
        reconnectAttempts++;

        Plugin.L.LogWarning($"Attempted reconnect: {reconnectAttempts}");

        _ = Plugin.Api.JoinAsync(TimeAttackConfig.GetLogin(), HandlerList.Handle);
    }
}
