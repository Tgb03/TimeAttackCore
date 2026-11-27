using CellMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TMPro;
using UnityEngine;

namespace TimeAttackCore.UI;

internal class RenderLeaderboardUI
{
    public enum LeaderboardType
    {
        Round,
        Points,
    };

    private static List<(string, TextMeshProUGUI)> textMeshes = [];
    private static HashSet<string> generated = [];

    public static List<(string, TextMeshProUGUI)> GenerateRound()
    {
        if (generated.Contains("ROUND"))
            return textMeshes;
        generated.Add("ROUND");

        textMeshes.Add((
            "ROUND",
            UIPage.Instance.AddText(
                    UIPage.Instance.GetPanel(),
                    "LeaderboardRoundUI",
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

        textMeshes.Add((
            "POINTS",
            UIPage.Instance.AddText(
                    UIPage.Instance.GetPanel(),
                    "LeaderboardPointsUI",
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
}
