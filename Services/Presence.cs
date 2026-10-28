namespace MOBWEB_TEST.Services
{
    public static class Presence
    {
        static CancellationTokenSource? _cts;

        public static void Start()
        {
            Stop();
            var cts = new CancellationTokenSource();
            _cts = cts;
            _ = RunAsync(cts.Token);
        }

        public static void Stop()
        {
            _cts?.Cancel();
            _cts = null;
        }

        static async Task RunAsync(CancellationToken ct)
        {
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
                do { await AuthService.SendHeartbeatAsync(); }
                while (await timer.WaitForNextTickAsync(ct));
            }
            catch (OperationCanceledException) { }
        }
    }
}