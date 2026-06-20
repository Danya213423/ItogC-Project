using System.Collections.Generic;

public class BlacklistService
{
    private readonly AppDatabase _db;

    public BlacklistService(AppDatabase db)
    {
        _db = db;
    }

    public void Add(string name) => _db.Add(name);

    public void Remove(string name) => _db.Remove(name);

    public List<string> GetAll() => _db.GetAll();
}