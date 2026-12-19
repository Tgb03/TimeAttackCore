using CellMenu;
using Il2CppInterop.Runtime.Injection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TMPro;
using UnityEngine;

namespace TimeAttackCore.UI;

internal class RenderLeaderboardUI: MonoBehaviour
{
    public RenderLeaderboardUI() { }

    public RenderLeaderboardUI(IntPtr ptr) : base(ptr) { }

    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<RenderLeaderboardUI>();
    }

    public enum LeaderboardType
    {
        Round,
        Points,
    };

    private static List<(string, TextMeshProUGUI)> textMeshes = [];
    private static HashSet<string> generated = [];
    public static eRoundPhase currentPhase { private set; get; } = eRoundPhase.Lobby;
    private static bool isPointsActive = false;

    public static List<(string, TextMeshProUGUI)> GenerateRound()
    {
        if (generated.Contains("ROUND"))
            return textMeshes;
        generated.Add("ROUND");

        textMeshes.Add((
            "ROUND",
            UIPage.Instance.AddText(
                    UIPage.Instance.GetPanel(),
                    "LeaderboardRoundUIROUND",
                    "",
                    new Vector2(0, 0),
                    new Vector2(2510, 720),
                    Color.white,
                    28,
                    TextAlignmentOptions.TopLeft
                )
            ));

        return textMeshes;
    }

    public static List<(string, TextMeshProUGUI)> GeneratePoints()
    {
        if (generated.Contains("POINTS"))
            return textMeshes;
        generated.Add("POINTS");

        var text = UIPage.Instance.AddText(
                    UIPage.Instance.GetPanel(),
                    "LeaderboardPointsUIPOINTS",
                    "POINTS Leaderboard",
                    new Vector2(0, 0),
                    new Vector2(750, 1000),
                    Color.white,
                    36,
                    TextAlignmentOptions.Top,
                    new Color(0 / 255f, 0 / 255f, 0 / 255f, 200 / 255f)
                );

        textMeshes.Add(("POINTS", text));
        SetPointsActive(false);

        return textMeshes;
    }

    public static void SetPointsActive(bool active)
    {
        isPointsActive = active;
        foreach ((string name, var entry) in textMeshes)
        {
            if (name != "POINTS") continue;
            
            entry.transform.parent.gameObject.SetActive(active);
        }
    }

    public static void OnPhaseChanged(eRoundPhase oldState, eRoundPhase newState)
    {
        currentPhase = newState;

        if (newState == eRoundPhase.Intermission || newState == eRoundPhase.Finished)
            SetPointsActive(true);
        else
            SetPointsActive(false);
    }

    public static void OnGameStateChanged(eGameStateName oldState, eGameStateName newState)
    {
        if (newState == eGameStateName.InLevel) SetPointsActive(false);
    }

    void Update()
    {
        eGameStateName currentGameState = GameStateManager.CurrentStateName;
        if (Input.GetKeyDown(KeyCode.Tab) && (
            currentGameState == eGameStateName.Lobby || 
            currentGameState == eGameStateName.Generating ||
            currentGameState == eGameStateName.ReadyToStopElevatorRide ||
            currentGameState == eGameStateName.StopElevatorRide ||
            currentGameState == eGameStateName.ReadyToStopElevatorRide ||
            currentGameState == eGameStateName.ReadyToStartLevel ||
            currentGameState == eGameStateName.ExpeditionAbort ||
            currentGameState == eGameStateName.ExpeditionSuccess ||
            currentGameState == eGameStateName.ExpeditionFail
            ))
        {
            SetPointsActive(!isPointsActive);
        }
    }
}
