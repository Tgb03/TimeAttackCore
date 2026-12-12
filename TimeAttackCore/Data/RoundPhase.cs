using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
namespace TimeAttackCore.Data;

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

internal enum eRoundPhase
{
    Lobby,
    Intermission,
    Running,
    Finished,
}

internal abstract class RoundPhase : ReceiveMessage { }

internal sealed class Lobby : RoundPhase { }

internal sealed class Intermission : RoundPhase
{
    public int next_round;

    public long? starts_at_ms;

    public long? end_at_ms;

    public long? starts_in_ms;
    public long? end_in_ms;

    public ExpeditionData? level;
}

internal sealed class Running : RoundPhase
{
    public int round;

    public long started_at_ms;

    public long? ends_at_ms;
    public long? ends_in_ms;

    public ExpeditionData? level;
}

internal sealed class Finished : RoundPhase { }

#nullable enable
internal sealed class RoundPhaseConverter : JsonConverter<RoundPhase>
{
    public override RoundPhase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument doc = JsonDocument.ParseValue(ref reader);
        JsonElement root = doc.RootElement;

        if (!root.TryGetProperty("phase", out JsonElement tag))
            throw new JsonException("Missing 'phase' property");

        string raw = root.GetRawText();

        return tag.GetString() switch
        {
            "lobby" => new Lobby(),
            "intermission" => JsonSerializer.Deserialize<Intermission>(raw, options),
            "running" => JsonSerializer.Deserialize<Running>(raw, options),
            "finished" => new Finished(),
            var other => throw new JsonException($"Unknown phase: {other}")
        };
    }

    public override void Write(Utf8JsonWriter writer, RoundPhase value, JsonSerializerOptions options)
        => throw new NotSupportedException();
}
#nullable disable