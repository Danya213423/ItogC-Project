using System.Collections.ObjectModel;

public class DispatcherViewModel
{
    private readonly ProcessService _processService;

    public ObservableCollection<ProcessItem> Processes { get; } = new();

    public DispatcherViewModel(ProcessService processService)
    {
        _processService = processService;
    }

    public void Refresh()
    {
        Processes.Clear();

        foreach (var p in _processService.GetProcesses())
            Processes.Add(p);
    }

    public void Kill(int pid)
    {
        _processService.Kill(pid);
    }
}