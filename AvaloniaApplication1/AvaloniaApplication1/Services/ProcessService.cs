using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public class ProcessService
{
    private readonly BlacklistService _blacklist;

    private Dictionary<int, TimeSpan> _prevCpu = new();
    private DateTime _last = DateTime.UtcNow;

    public ProcessService(BlacklistService blacklist)
    {
        _blacklist = blacklist;
    }

    public List<ProcessItem> GetProcesses()
    {
        var now = DateTime.UtcNow;
        var dt = (now - _last).TotalSeconds;
        _last = now;

        var result = new List<ProcessItem>();

        foreach (var p in Process.GetProcesses())
        {
            try
            {
                long mem = 0;
                try { mem = p.WorkingSet64 / 1024 / 1024; } catch { }

                var cpuTime = p.TotalProcessorTime;

                double cpu = 0;
                if (_prevCpu.TryGetValue(p.Id, out var old))
                {
                    cpu = (cpuTime - old).TotalMilliseconds /
                          (Environment.ProcessorCount * dt * 10);
                }

                _prevCpu[p.Id] = cpuTime;

                result.Add(new ProcessItem
                {
                    Id = p.Id,
                    Name = p.ProcessName,
                    MemoryMb = mem,
                    Cpu = Math.Round(cpu, 2),
                    Gpu = 0
                });
            }
            catch { }
        }

        return result.OrderByDescending(x => x.MemoryMb).ToList();
    }

    public void Kill(int pid)
    {
        try
        {
            Process.GetProcessById(pid).Kill(true);
        }
        catch { }
    }

    public void KillBlacklisted()
    {
        var list = _blacklist.GetAll();

        foreach (var name in list)
        {
            try
            {
                foreach (var p in Process.GetProcessesByName(name))
                {
                    try { p.Kill(true); } catch { }
                }
            }
            catch { }
        }
    }
}