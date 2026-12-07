using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeAttackCore.Data;

[Serializable]
public enum SessionType
{
    Admin,
    Caster,
    Player,
}

[Serializable]
public struct ConnectRequest
{
    public string username{ get; set; }
    public string password { get; set; }
    public string game_name { get; set; }
    public SessionType session_type { get; set; }
}

[Serializable]
public struct ConnectResponse
{
    public string token { get; set; }
}

[Serializable]
public enum LevelEndResult
{
    Wiped = 0,
    Retired = 1,
    Win = 2,
}

[Serializable]
public struct RunCompleted
{
    public ulong milliseconds;
    public LevelEndResult result;
}

[Serializable]
public struct RunStarted
{
    public string team_name;
    public List<PlayerData> player_datas;
}

[Serializable]
public struct PlayerData
{
    public string name;
    public uint[] loadout;
    
}

[Serializable]
public struct ExpeditionData
{
    public UInt32 rundown_id;
    public byte tier;
    public byte index;
    public Int32 seed;
}
