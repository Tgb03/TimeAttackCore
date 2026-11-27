using SNetwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeAttackCore.Data;

[Serializable]
internal class LeaderboardRender : ReceiveMessage
{
    public List<LeaderboardRenderEntry> entries;
    public string tag;

    public byte[] Serialize()
    {
        List<byte> result = [];

        result.AddRange(BitConverter.GetBytes(entries.Count));

        foreach (var entry in entries)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(entry.name);
            result.AddRange(BitConverter.GetBytes(bytes.Length));
            result.AddRange(bytes);

            result.AddRange(BitConverter.GetBytes(entry.position));
            result.AddRange(BitConverter.GetBytes(entry.points));
            result.AddRange(BitConverter.GetBytes(entry.isLocal));
        }

        byte[] bytes_tag = Encoding.UTF8.GetBytes(tag);
        result.AddRange(BitConverter.GetBytes(bytes_tag.Length));
        result.AddRange(bytes_tag);

        return result.ToArray();
    }

    public static LeaderboardRender Deserialize(byte[] data)
    {
        int offset = 0;

        string ReadString()
        {
            int len = BitConverter.ToInt32(data, offset);
            offset += sizeof(int);
            string s = Encoding.UTF8.GetString(data, offset, len);
            offset += len;
            return s;
        }

        int count = BitConverter.ToInt32(data, offset);
        offset += sizeof(int);

        var entries = new List<LeaderboardRenderEntry>(count);

        for (int i = 0; i < count; i++)
        {
            string name = ReadString();

            UInt64 position = (UInt64)BitConverter.ToInt64(data, offset);
            offset += sizeof(UInt64);

            int points = BitConverter.ToInt32(data, offset);
            offset += sizeof(int);

            bool isLocal = BitConverter.ToBoolean(data, offset);
            offset += sizeof(bool);

            entries.Add(new LeaderboardRenderEntry
            {
                name = name,
                position = position,
                points = points,
                isLocal = isLocal
            });
        }

        string tag = ReadString();

        return new LeaderboardRender { entries = entries, tag = tag };
    }

    public void SetLocalPlayer(string player)
    {
        foreach (var entry in entries)
        {
            if (entry.name == player)
                entry.isLocal = true;
        }
    }
}

[Serializable]
internal class LeaderboardRenderEntry
{
    public string name;
    public UInt64 position;
    public Int32 points;
    public bool isLocal = false;
}
