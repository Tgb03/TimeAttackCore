using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TimeAttackCore.Data;

namespace TimeAttackCore.ServerUpdates;

internal enum Result
{
    Continue,
    Exit,
}

internal interface IHandler
{
    Result Handle(string data);
}

public class HandlerList
{
    private static List<IHandler> handlers = [];
    private static JsonSerializerOptions defaultOptions = new()
    {
        IncludeFields = true,
    };

    public static void InitializeDefault() {
        handlers.Add(new LogRequest());
        handlers.Add(new LeaderboardHandle());
        handlers.Add(new RoundPhaseHandle());

        defaultOptions.Converters.Add(new ReceiveMessageConverter());
        defaultOptions.Converters.Add(new RoundPhaseConverter());
    }

    public static void Handle(string data)
    {
        foreach (var handler in handlers)
            if (handler.Handle(data) == Result.Exit)
                return;
    }

#nullable enable
    public static E? DeserializeInto<T, E>(string data)
    {
        return DeserializeInto<T, E>(data, defaultOptions);
    }

    public static E? DeserializeInto<T, E>(string data, JsonSerializerOptions options)
    {
        T? entry = JsonSerializer.Deserialize<T>(data, options);
        if (entry == null) return default;

        return entry switch
        {
            E result => result,
            _ => default,
        };
    }

    public static T? Deserialize<T>(string data)
    {
        return Deserialize<T>(data, defaultOptions);
    }

    public static T? Deserialize<T>(string data, JsonSerializerOptions options) { 
        return JsonSerializer.Deserialize<T>(data, options);
    }
#nullable disable
}
