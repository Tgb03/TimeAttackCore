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
using UnityEngine;

namespace TimeAttackCore.UI;

internal class StartExpedition : MonoBehaviour
{
    public StartExpedition() { }

    public StartExpedition(IntPtr ptr) : base(ptr) { }

    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<StartExpedition>();
    }

    private static bool ExpeditionExists = false;
    private static ExpeditionData ExpeditionData = new ExpeditionData { };

    private static bool StartExpeditionTrigger = false;
    
    public static void SetExpedition(ExpeditionData data)
    {
        ExpeditionExists = true;
        ExpeditionData = data;
    }

    public static void DoStartExpedition() {
        if (!TimeAttackConfig.DropAutomatically.Value)
            return;

        StartExpeditionTrigger = true;
    }

    public void Update()
    {
        if (GameStateManager.Current.m_currentStateName != eGameStateName.Lobby &&
            GameStateManager.Current.m_currentStateName != eGameStateName.FakeLobby &&
            GameStateManager.Current.m_currentStateName != eGameStateName.NoLobby &&
            GameStateManager.Current.m_currentStateName != eGameStateName.AfterLevel)
        {
            ExpeditionExists = false;
            StartExpeditionTrigger = false;

            return;
        }

        if (ExpeditionExists)
        {
            ExpeditionExists = false;

            Global.RundownIdToLoad = ExpeditionData.rundown_id;
            CM_Utils.SelectExpedition((eRundownTier)ExpeditionData.tier, ExpeditionData.index);
            SetSeed(ExpeditionData.seed);
        }

        if (StartExpeditionTrigger) {
            StartExpeditionTrigger = false;

            SetSeed(ExpeditionData.seed);
            GameStateManager.CurrentState.TryStartLevelTrigger();
        }
    }

    private static void SetSeed(int sessionSeed)
    {
        if (sessionSeed == 0 || sessionSeed == RundownManager.Current.m_activeExpedition.SessionSeed) return;

        RundownManager.Current.m_activeExpedition.SessionSeed = sessionSeed;
        var expData = RundownManager.GetActiveExpeditionData();
        expData.sessionSeed = sessionSeed;
        RundownManager.Current.SetActiveExpedition(expData, RundownManager.Current.m_activeExpedition);
    }
}
