using Il2CppInterop.Runtime.Injection;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.API;
using TimeAttackCore.Data;
using TMPro;
using UnityEngine;

namespace TimeAttackCore.UI;

internal class RenderTimerUI: MonoBehaviour
{
    public RenderTimerUI() { }

    public RenderTimerUI(IntPtr ptr) : base(ptr) { }

    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<RenderTimerUI>();
    }

    private static List<TextMeshProUGUI> textMeshes = null;
    private static long? unixTimestampTo = 0;
    private static long? nextUnixTimestampTo = 0;
    private static eRoundPhase previousRoundPhase = eRoundPhase.Lobby;
    private static eRoundPhase roundPhase = eRoundPhase.Lobby;

    public static Action<eRoundPhase, eRoundPhase> OnPhaseChange = (_, _) => { };

    public static void SetUnixTarget(long? first_target, long? second_target, eRoundPhase roundPhase)
    {
        previousRoundPhase = RenderTimerUI.roundPhase;
        RenderTimerUI.roundPhase = roundPhase;
        RenderTimerUI.unixTimestampTo = null;
        RenderTimerUI.nextUnixTimestampTo = null;

        if (RenderTimerUI.previousRoundPhase != roundPhase)
        {
            Plugin.L.LogWarning($"Phase change from {previousRoundPhase} to {roundPhase}");
            OnPhaseChange(RenderTimerUI.previousRoundPhase, roundPhase);
        }

        switch (roundPhase)
        {
            case eRoundPhase.Lobby:
                SetText("IN LOBBY");
                return;
            case eRoundPhase.Intermission:
                RenderTimerUI.unixTimestampTo = first_target;
                RenderTimerUI.nextUnixTimestampTo = second_target;
                return;
            case eRoundPhase.Running:
                RenderTimerUI.unixTimestampTo = first_target;
                if (!first_target.HasValue)
                    SetText("RUN STARTED");
                return;
            case eRoundPhase.Finished:
                SetText("GAME IS OVER");
                return;
        }
    }

    public static List<TextMeshProUGUI> GenerateTimer()
    {
        if (textMeshes != null) {
            return textMeshes;
        }
        textMeshes = [];

        textMeshes.Add(
            UIPage.Instance.AddText(
                    UIPage.Instance.GetPanel(),
                    "Timer",
                    "",
                    new Vector2(0, 0),
                    new Vector2(2510, 870),
                    Color.yellow,
                    48,
                    TextAlignmentOptions.TopLeft
                )
            );

        return textMeshes;
    }

    void Start()
    {
        GenerateTimer();
    }

    void Update()
    {
        if (roundPhase == eRoundPhase.Lobby || roundPhase == eRoundPhase.Finished || !unixTimestampTo.HasValue)
            return;

        long unix_milli_now = ServerClock.NowMs;
        long difference = unixTimestampTo.Value - unix_milli_now;

        while (difference < 0) {
            SetUnixTarget(nextUnixTimestampTo, null, roundPhase + 1);
            if (unixTimestampTo.HasValue)
                difference = unixTimestampTo.Value - unix_milli_now;
            else
            {
                difference = -1;
                return;
            }
        }

        long milliseconds = difference % 1000;
        long seconds = difference / 1000 % 60;
        long minutes = difference / 60000 % 60;
        long hours = difference / 3600000;

        string timerText = (hours > 0) switch
        {
            true => $"{hours:D2}:{minutes:D2}:{seconds:D2}",
            false => $"{minutes:D2}:{seconds:D2}"
        };

        string newText = roundPhase switch
        {
            eRoundPhase.Running => timerText,
            eRoundPhase.Intermission => $"Starting in: {timerText}:{milliseconds:D3}",
            _ => "",
        };

        SetText(newText);
    }

    private static void SetText(string text)
    {
        foreach (var entry in textMeshes)
        {
            entry.SetText(text);
        }
    }
}
