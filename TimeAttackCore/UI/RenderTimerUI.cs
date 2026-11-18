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

internal class RenderTimerUI: MonoBehaviour
{
    public RenderTimerUI() { }

    public RenderTimerUI(IntPtr ptr) : base(ptr) { }

    public static void Register()
    {
        ClassInjector.RegisterTypeInIl2Cpp<RenderTimerUI>();
    }

    private static List<TextMeshProUGUI> textMeshes = null;
    private static long unixTimestampTo = 0;
    private static long nextUnixTimestampTo = 0;
    private static eRoundPhase roundPhase;

    public static void SetUnixTarget(long target, eRoundPhase roundPhase, long nextTarget = 0)
    {
        if (roundPhase == eRoundPhase.Lobby)
        {
            SetText("IN LOBBY");
        }

        if (roundPhase == eRoundPhase.Finished)
        {
            SetText("GAME IS OVER");
        }

        RenderTimerUI.unixTimestampTo = target;
        RenderTimerUI.nextUnixTimestampTo = nextTarget;
        RenderTimerUI.roundPhase = roundPhase;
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
        if (roundPhase == eRoundPhase.Lobby || roundPhase == eRoundPhase.Finished)
            return;

        long unix_milli_now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        long difference = unixTimestampTo - unix_milli_now;
        if (difference < 0) {
            if (roundPhase == eRoundPhase.Intermission && nextUnixTimestampTo > unix_milli_now)
                SetUnixTarget(nextUnixTimestampTo, eRoundPhase.Running);
            else
                return;

            if (roundPhase == eRoundPhase.Running && nextUnixTimestampTo > unix_milli_now)
            {
                SetUnixTarget(0, eRoundPhase.Finished);
                return;
            }

            difference = unixTimestampTo - unix_milli_now;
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
