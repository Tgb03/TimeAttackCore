using CellMenu;
using Globals;
using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TimeAttackCore.LobbySync;
using TimeAttackCore.UI;

namespace TimeAttackCore.ServerUpdates;

internal class RoundPhaseHandle : IHandler
{
    private bool was_in_intermission = false;

    public Result Handle(string data)
    {
#nullable enable
        RoundPhase? roundPhase = HandlerList.DeserializeInto<ReceiveMessage, RoundPhase>(data);
        if (roundPhase == null)
            return Result.Continue;
#nullable disable

        switch (roundPhase)
        {
            case Lobby:
                was_in_intermission = false;
                LobbySync.LobbySync.SendTimer(0, eRoundPhase.Lobby);
                RenderTimerUI.SetUnixTarget(0, eRoundPhase.Lobby);
                break;
            case Intermission i:
                if (i.starts_at_ms.HasValue)
                {
                    long start = i.starts_at_ms.Value;
                    long end = i.end_at_ms.HasValue switch
                    {
                        true => i.end_at_ms.Value,
                        false => 0,
                    };

                    LobbySync.LobbySync.SendTimer(start, eRoundPhase.Intermission, end);
                    RenderTimerUI.SetUnixTarget(start, eRoundPhase.Intermission, end);
                }
                if (i.level.HasValue)
                {
                    SetExpedition(i.level.Value);
                    was_in_intermission = true;
                }
                break;
            case Running r:
                LobbySync.LobbySync.SendTimer(r.ends_at_ms, eRoundPhase.Running);
                RenderTimerUI.SetUnixTarget(r.ends_at_ms, eRoundPhase.Running);

                if (r.level.HasValue)
                {
                    SetExpedition(r.level.Value);
                    if (was_in_intermission)
                    {
                        StartGame(r.level.Value);
                    }
                    was_in_intermission = false;
                }
                break;
            case Finished:
                was_in_intermission = false;
                LobbySync.LobbySync.SendTimer(0, eRoundPhase.Finished);
                RenderTimerUI.SetUnixTarget(0, eRoundPhase.Finished);
                break;
        }

        return Result.Exit;
    }

    private static void SetExpedition(ExpeditionData data)
    {
        if (SNet.IsInLobby && SNet.IsMaster)
        {
            // Global.RundownIdToLoad = data.rundown_id;
            // CM_Utils.SelectExpedition((eRundownTier)data.tier, data.index);
        }
    }

    private static void StartGame(ExpeditionData data)
    {
        if (SNet.IsInLobby && SNet.IsMaster)
        {
            pActiveExpedition expedition = RundownManager.GetActiveExpeditionData();

            if (Global.RundownIdToLoad != data.rundown_id) {
                Plugin.L.LogError($"Rejected StartGame because RundownID {Global.RundownIdToLoad} does not match expected: {data.rundown_id}");
                return;
            };
            if (expedition.tier != (eRundownTier)data.tier)
            {
                Plugin.L.LogError($"Rejected StartGame because tier {expedition.tier} does not match expected: {(eRundownTier)data.tier}");
                return;
            }
            if (expedition.expeditionIndex != data.index)
            {
                Plugin.L.LogError($"Rejected StartGame because index {expedition.expeditionIndex} does not match expected: {data.index}");
                return;
            }

            if (data.seed != 0) 
                expedition.sessionSeed = data.seed;

            // GameStateManager.CurrentState.TryStartLevelTrigger();
        }
    }
}
