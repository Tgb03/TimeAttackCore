using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeAttackCore.ServerUpdates;

internal class LogRequest : IHandler
{
    public Result Handle(string data)
    {
        Plugin.L.LogMessage($"received: {data}");
        return Result.Continue;
    }
}
