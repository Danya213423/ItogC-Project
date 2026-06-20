using System;
using System.Threading;
using System.Threading.Tasks;

public class MonitoringService
{
    private readonly ProcessService _processService;
    private CancellationTokenSource? _cts;

    public MonitoringService(ProcessService processService)
    {
        _processService = processService;
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();

        Task.Run(async () =>
        {
            while (!_cts!.IsCancellationRequested)
            {
                _processService.KillBlacklisted();
                await Task.Delay(3000);
            }
        });
    }

    public void Stop()
    {
        _cts?.Cancel();
    }
}