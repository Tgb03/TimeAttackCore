using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using System.Reflection;
using TimeAttackCore;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TimeAttackCore.LobbySync;
using TimeAttackCore.ServerUpdates;
using TimeAttackCore.UI;
using UnityEngine;

[assembly: AssemblyVersion(Plugin.VERSION)]
[assembly: AssemblyFileVersion(Plugin.VERSION)]
[assembly: AssemblyInformationalVersion(Plugin.VERSION)]

namespace TimeAttackCore;

[BepInPlugin(GUID, MOD_NAME, VERSION)]
[BepInDependency("dev.gtfomodding.gtfo-api")]
public class Plugin : BasePlugin
{
    public const string GUID = "dev.Tgb03.gtfo.TimeAttackCore";
    public const string MOD_NAME = ManifestInfo.TSName;
    public const string VERSION = ManifestInfo.TSVersion;

    internal static ManualLogSource L;
    internal static ApiClient Api;
    
    private static readonly Harmony _harmony = new(GUID);
    private static bool initialized = false;
    
    public override void Load()
    {
        L = Log;

        TimeAttackConfig.Initialize(Config);
        Api = new ApiClient(new System.Uri(TimeAttackConfig.ServerAddress.Value));
        RenderTimerUI.Register();
        StartExpedition.Register();
        Reconnect.Register();
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
        GTFO.API.EventAPI.OnGameStateChanged += Initializer;
        GTFO.API.EventAPI.OnGameStateChanged += LevelTimer.OnGameStateChanged;
        
        L.LogInfo("Plugin loaded!");
    }

    public static async void Initializer(eGameStateName oldState, eGameStateName newState)
    {
        if (oldState != eGameStateName.Offline || newState != eGameStateName.NoLobby)
            return;

        if (initialized)
            return;
        initialized = true;

        UIPage.Initialize();
        HandlerList.InitializeDefault();
        JoinGame.StartupLoad();
        _ = ServerClock.SyncAsync();
        var go = new GameObject("RenderTimerUI_Host");
        GameObject.DontDestroyOnLoad(go);
        go.hideFlags = HideFlags.HideAndDontSave;
        go.AddComponent<RenderTimerUI>();
        LobbySync.LobbySync.Initialize();

        if (TimeAttackConfig.DropAutomatically.Value)
        {
            go.AddComponent<StartExpedition>();
        }

        go.AddComponent<Reconnect>();

        if (TimeAttackConfig.ConnectOnStartup.Value)
        {
            _ = Api.JoinAsync(TimeAttackConfig.GetLogin(), HandlerList.Handle);
        }
    }
}