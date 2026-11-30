using System;
using System.Threading;
using CountdownTool;
internal static class CounterTests {
    private static void Check(bool result, string message) { if (!result) throw new Exception(message); }
    public static int Main() {
        try {
            var timer = new Counter(TimeSpan.FromSeconds(5));
            Check(!timer.Running && timer.Remaining == TimeSpan.FromSeconds(5), "Initial state");
            timer.Start(); Thread.Sleep(80); timer.Pause();
            TimeSpan paused = timer.Remaining;
            Check(paused < TimeSpan.FromSeconds(5) && paused > TimeSpan.Zero, "Elapsed time");
            Thread.Sleep(80); Check(timer.Remaining == paused && !timer.Running, "Pause must freeze remaining time");
            timer.Start(); Thread.Sleep(80); timer.Pause(); Check(timer.Remaining < paused, "Resume");
            timer.Reset(TimeSpan.FromMilliseconds(40)); timer.Start(); Thread.Sleep(100);
            Check(timer.Remaining == TimeSpan.Zero, "Expiration clamps to zero");
            timer.Pause(); Check(!timer.Running, "Stop after expiration");
            timer.Reset(TimeSpan.Zero); timer.Start(); Check(!timer.Running, "Zero duration does not run");
            timer.Reset(TimeSpan.FromHours(99)); Check(timer.Remaining == TimeSpan.FromHours(99), "Long duration reset");
            Console.WriteLine("PASS: initialization, pause, resume, expiration, zero duration and reset."); return 0;
        } catch (Exception ex) { Console.Error.WriteLine("FAIL: " + ex.Message); return 1; }
    }
}
