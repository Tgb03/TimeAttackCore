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

        string username = SNet.LocalPlayer.NickName;
        string gameName = string.Empty;
        string password = string.Empty;

        if (TimeAttackConfig.GameName.Value != "" && TimeAttackConfig.GamePassword.Value != "")
        {
            gameName = TimeAttackConfig.GameName.Value;
            password = TimeAttackConfig.GamePassword.Value;
        }
        else
        {
            string text = GUIUtility.systemCopyBuffer;
            int position = text.IndexOf('/');
            gameName = text[..position];
            password = text[(position + 1)..];
        }

        _ = Plugin.Api.JoinAsync(username, password, gameName, HandlerList.Handle);
    }
}
