using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TimeAttackCore.Data;

[Serializable]
internal abstract class ReceiveMessage {}

#nullable enable
internal sealed class ReceiveMessageConverter : JsonConverter<ReceiveMessage>
{
    public override ReceiveMessage? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument doc = JsonDocument.ParseValue(ref reader);
        JsonElement root = doc.RootElement;

        if (!root.TryGetProperty("type", out JsonElement tag))
            throw new JsonException("Missing 'type' property");

        if (!root.TryGetProperty("data", out JsonElement data))
            throw new JsonException("Missing 'data' property");

        string raw = data.GetRawText();

        return tag.GetString() switch
        {
            "RoundPhase" => JsonSerializer.Deserialize<RoundPhase>(raw, options),
            "Leaderboard" => JsonSerializer.Deserialize<LeaderboardRender>(raw, options),
            var other => throw new JsonException($"Unknown type: {other}")
        };
    }

    public override void Write(Utf8JsonWriter writer, ReceiveMessage value, JsonSerializerOptions options)
        => throw new NotSupportedException();
}
#nullable disable