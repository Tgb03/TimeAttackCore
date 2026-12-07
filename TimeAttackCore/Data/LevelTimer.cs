using Player;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TimeAttackCore.API;

namespace TimeAttackCore.Data;

internal class LevelTimer
{
    public static LevelTimer Instance = null;

    private DateTime startStamp;

    public LevelTimer()
    {
        startStamp = DateTime.Now;
    }

    public UInt32 GetDuration()
    {
        DateTime endStamp = DateTime.Now;

        return (UInt32)(endStamp - startStamp).TotalMilliseconds;
    }

    public static void OnGameStateChanged(eGameStateName oldState, eGameStateName newState)
    {
        if (oldState == eGameStateName.ReadyToStartLevel && newState == eGameStateName.InLevel)
        {
            LevelTimer.Instance = new LevelTimer();
            _ = ApiClient.ApiInstance.SendAsync<RunStarted>(BuildRunStarted());
        }

        if (oldState == eGameStateName.InLevel && newState != eGameStateName.InLevel)
        {
            if (LevelTimer.Instance == null)
                return;

            UInt32 timeInLevel = LevelTimer.Instance.GetDuration();
            LevelTimer.Instance = null;
            LevelEndResult result = newState switch
            {
                eGameStateName.ExpeditionSuccess => LevelEndResult.Win,
                eGameStateName.ExpeditionFail => LevelEndResult.Wiped,
                _ => LevelEndResult.Retired
            };

            RunCompleted run = new RunCompleted 
            {
                milliseconds = timeInLevel,
                result = result,
            };

            _ = ApiClient.ApiInstance.SendAsync<RunCompleted>(run);
        }
    }

    private static RunStarted BuildRunStarted()
    {
        RunStarted result = new RunStarted();
        result.team_name = TimeAttackConfig.GetTeamName();
        result.player_datas = [];

        foreach (var player in SNet.Lobby.Players)
        {
            if (player == null) continue;
            var backpack = PlayerBackpackManager.GetBackpack(player);
            uint[] loadoutList = [0, 0, 0, 0];

            if (backpack.TryGetBackpackItem(InventorySlot.GearMelee, out BackpackItem item0)) loadoutList[0] = item0.Instance.ItemDataBlock.persistentID;
            if (backpack.TryGetBackpackItem(InventorySlot.GearStandard, out BackpackItem item1)) loadoutList[1] = item1.Instance.ItemDataBlock.persistentID;
            if (backpack.TryGetBackpackItem(InventorySlot.GearSpecial, out BackpackItem item2)) loadoutList[2] = item2.Instance.ItemDataBlock.persistentID;
            if (backpack.TryGetBackpackItem(InventorySlot.GearClass, out BackpackItem item3)) loadoutList[3] = item3.Instance.ItemDataBlock.persistentID;

            result.player_datas.Add(new PlayerData { 
                name = player.name,
                loadout = loadoutList
            });
        }

        return result;
    }
}
