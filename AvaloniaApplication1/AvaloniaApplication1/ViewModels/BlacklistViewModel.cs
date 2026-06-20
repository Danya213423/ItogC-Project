using System.Collections.ObjectModel;

public class BlacklistViewModel
{
    private readonly BlacklistService _service;

    public ObservableCollection<string> Items { get; } = new();

    public BlacklistViewModel(BlacklistService service)
    {
        _service = service;
    }

    public void Refresh()
    {
        Items.Clear();

        foreach (var i in _service.GetAll())
            Items.Add(i);
    }

    public void Remove(string name)
    {
        _service.Remove(name);
        Refresh();
    }
}