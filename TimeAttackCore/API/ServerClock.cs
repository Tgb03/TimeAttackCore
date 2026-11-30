using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TimeAttackCore.API;

internal class ServerClock
{
    private static long offsetMs = 0;

    public static long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + Interlocked.Read(ref offsetMs);

    public static async Task SyncAsync(int samples = 8)
    {
        long bestRtt = await ApiClient.SyncAsync(samples);
        Interlocked.Exchange(ref offsetMs, bestRtt);
    }
}
