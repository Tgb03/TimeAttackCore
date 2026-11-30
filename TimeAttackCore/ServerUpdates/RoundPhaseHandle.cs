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
using UnityEngine.UI;

namespace TimeAttackCore.ServerUpdates;

internal class RoundPhaseHandle : IHandler
{
    public static ExpeditionData? lastData = null;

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
                lastData = i.level;
                LobbySync.LobbySync.SendTimer(i.starts_at_ms, i.end_at_ms, eRoundPhase.Intermission);
                RenderTimerUI.SetUnixTarget(i.starts_at_ms, i.end_at_ms, eRoundPhase.Intermission);
                break;
            case Running r:
                lastData = r.level;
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
}
