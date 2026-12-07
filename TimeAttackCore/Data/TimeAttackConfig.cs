using BepInEx.Configuration;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TimeAttackCore.Data;


internal class TimeAttackConfig
{
    public static ConfigEntry<string> TeamName { get; private set; }
    public static ConfigEntry<string> ServerAddress { get; private set; }
    public static ConfigEntry<string> GameName { get; private set; }
    public static ConfigEntry<string> GamePassword { get; private set; }
    public static ConfigEntry<bool> ShowMilliseconds { get; private set; }
    public static ConfigEntry<bool> ConnectOnStartup { get; private set; }
    public static ConfigEntry<bool> DropAutomatically { get; private set; }
    public static ConfigEntry<bool> ShowSelfLeaderboardGreen { get; private set; }

    internal static void Initialize(ConfigFile cfg)
    {
        TeamName = cfg.Bind("General", "TeamName", "", "Name of the team, applies if host, otherwise host name is used.");
        ServerAddress = cfg.Bind("Technical", "ServerAddress", "", "Address of the server used to host the games.");
        GameName = cfg.Bind("Technical", "GameName", "", "Name of the game you are going to join. Empty means no automatic joining.");
        GamePassword = cfg.Bind("Technical", "GamePassword", "", "Password of the game you are going to join. Empty means no automatic joining.");
        ShowMilliseconds = cfg.Bind("Technical", "ShowMilliseconds", false, "Show the milliseconds of players on the leaderboard.");
        ConnectOnStartup = cfg.Bind("Technical", "ConnectOnStartup", false, "Automatically connect to the game server on startup.");
        DropAutomatically = cfg.Bind("Technical", "DropAutomatically", true, "Automatically drop into the level when the game server starts.");
        ShowSelfLeaderboardGreen = cfg.Bind("Technical", "ShowSelfLeaderboardGreen", true, "Show your own team's name on the leaderboard as green.");
    }

    internal static string GetTeamName()
    {
        return TeamName.Value == "" ? SNet.LocalPlayer.NickName : TeamName.Value;
    }

    internal static LoginInformation GetLogin()
    {
        string username = GetTeamName();
        string gameName;
        string password;

        if (GameName.Value != "" && GamePassword.Value != "")
        {
            gameName = GameName.Value;
            password = GamePassword.Value;
        }
        else
        {
            string text = GUIUtility.systemCopyBuffer;
            int position = text.IndexOf('/');
            gameName = text[..position];
            password = text[(position + 1)..];
        }

        return new LoginInformation { 
            username = username,
            gameName = gameName,
            password = password
        };
    }
}

internal struct LoginInformation
{
    public string username;
    public string gameName;
    public string password;
}
