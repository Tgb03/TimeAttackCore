using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TimeAttackCore.Patches;
using TimeAttackCore.UI;
using TMPro;

namespace TimeAttackCore.ServerUpdates;

internal class LeaderboardHandle : IHandler
{
    private List<(string, TextMeshProUGUI)> textMeshes = [];

    public LeaderboardHandle()
    {
        textMeshes = RenderLeaderboardUI.GenerateRound();
        textMeshes = RenderLeaderboardUI.GeneratePoints();
    }

    public Result Handle(string data)
    {
#nullable enable
        LeaderboardRender? leaderboard = HandlerList.DeserializeInto<ReceiveMessage, LeaderboardRender>(data);
        if (leaderboard == null)
            return Result.Continue;
#nullable disable

        leaderboard.SetLocalPlayer(TimeAttackConfig.GetTeamName());
        RenderLeaderboard(leaderboard);
        LobbySync.LobbySync.SendLeaderboardRender(leaderboard);
        SNet_SyncManager_Patches.SetLeaderboard(leaderboard);
        return Result.Exit;
    }

    internal void RenderLeaderboard(LeaderboardRender render)
    {
        if (textMeshes == null) return;

        string text = $"{render.tag} LEADERBOARD:\n";
        int maxSize = GetMaxSizeName(render);

        foreach (var entry in render.entries)
        {
            text += ConvertEntry(entry, maxSize, render.tag);
        }

        foreach (var (tag, textMesh) in textMeshes)
            if (tag == render.tag)
                textMesh.SetText(text);
    }

    private static int GetMaxSizeName(LeaderboardRender render)
    {
        int maxSize = 0;
        foreach (var entry in render.entries)
        {
            maxSize = Math.Max(maxSize, entry.name.Length);
        }
        return maxSize;
    }

    private static string ConvertEntry(LeaderboardRenderEntry entry, int nameSize, string tag)
    {
        string result = tag switch
        {
            "ROUND" => $"{entry.position + 1:D2} {entry.name.PadRight(nameSize)} {ConvertPointsToTime(entry.points)}\n",
            _ => $"{entry.position + 1:D2} {entry.name.PadRight(nameSize)} {entry.points,5}\n",
        };

        if (entry.isLocal && TimeAttackConfig.ShowSelfLeaderboardGreen.Value)
            result = $"<color=green>{result}</color>";

        return result;
    }

    private static string ConvertPointsToTime(Int32 milliseconds)
    {
        if (milliseconds == Int32.MinValue) return "SECRET";

        int milli = milliseconds % 1000;
        int seconds = milliseconds / 1000 % 60;
        int minutes = milliseconds / 60000 % 60;

        if (TimeAttackConfig.ShowMilliseconds.Value)
            return $"{minutes:D2}:{seconds:D2}:{milli:D3}";
        else 
            return $"{minutes:D2}:{seconds:D2}";
    }
}
