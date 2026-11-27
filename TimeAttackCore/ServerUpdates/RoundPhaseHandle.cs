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
                LobbySync.LobbySync.SendTimer(null, null, eRoundPhase.Lobby);
                RenderTimerUI.SetUnixTarget(null, null, eRoundPhase.Lobby);
                break;
            case Intermission i:    
                LobbySync.LobbySync.SendTimer(i.starts_at_ms, i.end_at_ms, eRoundPhase.Intermission);
                RenderTimerUI.SetUnixTarget(i.starts_at_ms, i.end_at_ms, eRoundPhase.Intermission);
                break;
            case Running r:
                LobbySync.LobbySync.SendTimer(r.ends_at_ms, null, eRoundPhase.Running);
                RenderTimerUI.SetUnixTarget(r.ends_at_ms, null, eRoundPhase.Running);
                break;
            case Finished:
                LobbySync.LobbySync.SendTimer(null, null, eRoundPhase.Finished);
                RenderTimerUI.SetUnixTarget(null, null, eRoundPhase.Finished);
                break;
        }

        return Result.Exit;
    }

    private static void SetExpedition(ExpeditionData data)
    {
        if (SNet.IsInLobby && SNet.IsMaster)
        {
            StartExpedition.SetExpedition(data);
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

            StartExpedition.DoStartExpedition();
        }
    }
}
