using CellMenu;
using Globals;
using Il2CppInterop.Runtime.Injection;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TimeAttackCore.Patches;
using TimeAttackCore.ServerUpdates;
using UnityEngine;

namespace TimeAttackCore.UI;

internal struct RegisterStartExpeditionInfo
{
    public RegisterStartExpeditionInfo() { }

    public HashSet<eGameStateName> allowedGameStates = [];
    public ExpeditionData? expeditionData = null;
    public bool RequiresMaster = false;
    public bool StartGame = false;

    public void AddGameState(eGameStateName name)
    {
        allowedGameStates.Add(name);
    }
}

internal class StartExpedition : MonoBehaviour
{
    public StartExpedition() { }

    public StartExpedition(IntPtr ptr) : base(ptr) { }

    private static List<RegisterStartExpeditionInfo> registered = [];
    private static HashSet<eGameStateName> ALL_STATES = [
        eGameStateName.Inactive,
        eGameStateName.Startup,
        eGameStateName.Offline,
        eGameStateName.FakeLobby,
        eGameStateName.NoLobby,
        eGameStateName.Lobby,
        eGameStateName.Generating,
        eGameStateName.ReadyToStopElevatorRide,
        eGameStateName.StopElevatorRide,
        eGameStateName.ReadyToStartLevel,
        eGameStateName.InLevel,
        eGameStateName.AfterLevel,
        eGameStateName.Slim,
        eGameStateName.CaptureRecall,
        eGameStateName.ExpeditionSuccess,
        eGameStateName.ExpeditionFail,
        eGameStateName.ExpeditionAbort
    ];
    
    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<StartExpedition>();

        RenderTimerUI.OnPhaseChange += (eRoundPhase previous, eRoundPhase current) => {
            if (previous == eRoundPhase.Lobby && current == eRoundPhase.Intermission)
                RegisterExpedition(new RegisterStartExpeditionInfo
                {
                    allowedGameStates = ALL_STATES,
                    RequiresMaster = true,
                    StartGame = false,
                    expeditionData = RoundPhaseHandle.lastData
                });

            if (previous == eRoundPhase.Intermission && current == eRoundPhase.Running)
                RegisterExpedition(new RegisterStartExpeditionInfo { 
                    allowedGameStates = [ eGameStateName.Lobby ],
                    RequiresMaster = true,
                    StartGame = true,
                    expeditionData = RoundPhaseHandle.lastData
                });
        };
    }

    public static void RegisterExpedition(RegisterStartExpeditionInfo info)
    {
        registered.Add(info);
    }

    public void Update()
    {
        if (registered.Count == 0) return;

        foreach (var registered in registered)
        {
            if (Attempt(registered))
                break;
        }

        registered.Clear();
    }

    private static bool Attempt(RegisterStartExpeditionInfo info)
    {
        // check game state:
        if (!info.allowedGameStates.Contains(GameStateManager.CurrentStateName))
            return false;

        // check master
        if (info.RequiresMaster && !SNet.IsMaster)
            return false;

        pActiveExpedition expData = RundownManager.GetActiveExpeditionData();

        // check expedition data and set the data to correct info if needed
        if (info.expeditionData.HasValue && (
            info.expeditionData.Value.rundown_id != Global.RundownIdToLoad ||
            (eRundownTier)info.expeditionData.Value.tier != expData.tier ||
            info.expeditionData.Value.index != expData.expeditionIndex ||
            info.expeditionData.Value.seed != 0 &&
            info.expeditionData.Value.seed != expData.sessionSeed
            ))
        {
            ChangeExpedition(info.expeditionData.Value);
        }

        if (info.StartGame && TimeAttackConfig.DropAutomatically.Value)
            StartNow();

        return true;
    }

    private static void StartNow()
    {
        GameStateManager.CurrentState.TryStartLevelTrigger();
    }

    private static void ChangeExpedition(ExpeditionData ExpeditionData)
    {
        Global.RundownIdToLoad = ExpeditionData.rundown_id;
        RundownManager.ActiveExpedition.SessionSeed = ExpeditionData.seed;
        RundownManager_Patch.forceSeed = ExpeditionData.seed;
        CM_Utils.SelectExpedition((eRundownTier)ExpeditionData.tier, ExpeditionData.index);
    }
}
