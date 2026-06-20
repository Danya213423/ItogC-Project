public class MainViewModel
{
    public DispatcherViewModel Dispatcher { get; }
    public BlacklistViewModel Blacklist { get; }

    public MainViewModel(DispatcherViewModel d, BlacklistViewModel b)
    {
        Dispatcher = d;
        Blacklist = b;
    }
}