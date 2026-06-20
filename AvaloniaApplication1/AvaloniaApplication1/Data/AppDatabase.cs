using Microsoft.Data.Sqlite;
using System.Collections.Generic;

public class AppDatabase
{
    private const string Db = "Data Source=blacklist.db";

    public AppDatabase()
    {
        using var connection = new SqliteConnection(Db);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText =
        @"
        CREATE TABLE IF NOT EXISTS Blacklist
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ProcessName TEXT UNIQUE
        );";

        cmd.ExecuteNonQuery();
    }

    public void Add(string name)
    {
        using var connection = new SqliteConnection(Db);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT OR IGNORE INTO Blacklist(ProcessName) VALUES(@n)";
        cmd.Parameters.AddWithValue("@n", name);
        cmd.ExecuteNonQuery();
    }

    public void Remove(string name)
    {
        using var connection = new SqliteConnection(Db);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Blacklist WHERE ProcessName=@n";
        cmd.Parameters.AddWithValue("@n", name);
        cmd.ExecuteNonQuery();
    }

    public List<string> GetAll()
    {
        var list = new List<string>();

        using var connection = new SqliteConnection(Db);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT ProcessName FROM Blacklist";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(reader.GetString(0));

        return list;
    }
}