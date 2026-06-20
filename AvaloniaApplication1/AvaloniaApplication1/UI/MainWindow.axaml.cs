using Avalonia.Controls;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();

        var db = new AppDatabase();
        var blacklist = new BlacklistService(db);
        var process = new ProcessService(blacklist);

        var monitoring = new MonitoringService(process);
        monitoring.Start();

        _vm = new MainViewModel(
            new DispatcherViewModel(process),
            new BlacklistViewModel(blacklist)
        );

        DataContext = _vm;

        _vm.Dispatcher.Refresh();
        _vm.Blacklist.Refresh();
    }
}