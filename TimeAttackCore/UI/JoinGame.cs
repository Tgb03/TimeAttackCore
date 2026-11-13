using CellMenu;
using GameData;
using GTFO.API;
using Il2CppInterop.Runtime.Injection;
using Player;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TimeAttackCore.ServerUpdates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TimeAttackCore.UI;

internal class JoinGame
{
    public static string GameName = "";
    public static string Password = "";

    private static List<GameObject> spawnedObjects = [];

    public static void StartupLoad()
    {
        Transform ShareServerId = GameObject.Find("MainMenuLayer")
            .transform
            .FindChild("CM_PageLoadout_CellUI(Clone)")
            .FindChild("MovingContent")
            .FindChild("ShareServerId");
        GameObject shareTextClone = GameObject.Instantiate(ShareServerId.FindChild("ShareText").gameObject);
        TMP_Localizer localizer1 = shareTextClone.GetComponent<TMP_Localizer>();
        GameObject buttonCopyCodeClone = GameObject.Instantiate(ShareServerId.FindChild("Button Copy Clipboard").gameObject);
        TMP_Localizer localizer2 = buttonCopyCodeClone.GetComponent<TMP_Localizer>();
        GameObject.Destroy(localizer1);
        GameObject.Destroy(localizer2);
        shareTextClone.transform.SetParent(ShareServerId, false);
        buttonCopyCodeClone.transform.SetParent(ShareServerId, false);
        
        TextMeshPro textMesh = shareTextClone.GetComponent<TextMeshPro>();
        textMesh.text = "<size=28>GTFO Time Attack:</size>";
        textMesh.transform.position -= new Vector3(0, 300, 0);

        CM_Item buttonLogic = buttonCopyCodeClone.GetComponent<CM_Item>();
        buttonLogic.OnBtnPressCallback = (Il2CppSystem.Action<int>)OnBtnPressCallback;
        buttonLogic.m_texts[0].text = "Join with code";
        buttonLogic.transform.position -= new Vector3(0, 200, 0);

        spawnedObjects.Add(shareTextClone);
        spawnedObjects.Add(buttonCopyCodeClone);
    }

    public static void SetVisible(bool visible)
    {
        foreach (var obj in spawnedObjects)
        {
            obj.SetActive(visible);
        }
    }

    private static async Task JoinGameAsync(string username, string password, string gameName)
    {
        await Plugin.Api.JoinAsync(username, password, gameName, HandlerList.Handle);
        await Task.Delay(500);
        OnJoinFinish();
    }

    private static void OnBtnPressCallback(int value)
    {
        if (!SNet.IsMaster)
        {
            SetVisible(false);
            return;
        }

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

        _ = JoinGameAsync(username, password, gameName);
    }

    public static void OnJoinFinish()
    {
        SetVisible(!ApiClient.GetIsConnected());
    }
}
