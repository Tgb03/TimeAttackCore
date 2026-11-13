using Il2CppInterop.Runtime.Injection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    private static bool inRound;

    public static void SetUnixTarget(long target, bool inRound, long nextTarget = 0)
    {
        RenderTimerUI.unixTimestampTo = target;
        RenderTimerUI.nextUnixTimestampTo = nextTarget;
        RenderTimerUI.inRound = inRound;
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
        long difference = unixTimestampTo - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (difference < 0) {
            if (inRound == false && nextUnixTimestampTo > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
                SetUnixTarget(nextUnixTimestampTo, true);
            else
                return;
            
            difference = unixTimestampTo - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        long seconds = difference / 1000 % 60;
        long minutes = difference / 60000 % 60;
        long hours = difference / 3600000;

        string timerText = (hours > 0) switch
        {
            true => $"{hours:D2}:{minutes:D2}:{seconds:D2}",
            false => $"{minutes:D2}:{seconds:D2}"
        };

        string newText = inRound switch
        {
            true => timerText,
            false => $"Starting in: {timerText}"
        };

        foreach (var text in textMeshes)
        {
            text.SetText(newText);
        }
    }
}
