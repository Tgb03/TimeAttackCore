using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeAttackCore.Data;


internal class TimeAttackConfig
{
    public static ConfigEntry<string> ServerAddress { get; private set; }
    public static ConfigEntry<string> GameName { get; private set; }
    public static ConfigEntry<string> GamePassword { get; private set; }
    public static ConfigEntry<bool> ShowMilliseconds { get; private set; }

    internal static void Initialize(ConfigFile cfg)
    {
        ServerAddress = cfg.Bind("General", "ServerAddress", "", "Address of the server used to host the games");
        GameName = cfg.Bind("General", "GameName", "", "Name of the game you are going to join. Empty means no automatic joining.");
        GamePassword = cfg.Bind("General", "GamePassword", "", "Password of the game you are going to join. Empty means no automatic joining.");
        ShowMilliseconds = cfg.Bind("General", "ShowMilliseconds", false, "Show the milliseconds of players on the leaderboard");
    }
}
