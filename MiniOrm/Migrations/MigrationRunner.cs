using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Npgsql;

namespace MiniOrm.Migrations;

public class MigrationRunner(NpgsqlConnection connection)
{
    private const string TrackingTable = "__migrations";

    public void EnsureTrackingTable()
    {
        var sql = $"""
            CREATE TABLE IF NOT EXISTS {TrackingTable} (
                id         SERIAL PRIMARY KEY,
                name       TEXT NOT NULL UNIQUE,
                applied_at TIMESTAMP WITHOUT TIME ZONE DEFAULT NOW()
            );
            """;
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.ExecuteNonQuery();
    }

    public List<string> GetAppliedMigrations()
    {
        var applied = new List<string>();
        using var cmd = new NpgsqlCommand(
            $"SELECT name FROM {TrackingTable} ORDER BY id;", connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            applied.Add(reader.GetString(0));
        return applied;
    }

    public void MigrateUp(Migration migration)
    {
        var applied = GetAppliedMigrations();
        if (applied.Contains(migration.Name))
        {
            Console.WriteLine($"[Migration] '{migration.Name}' već je primijenjena, preskačem.");
            return;
        }

        Console.WriteLine($"[Migration] Primjenjujem '{migration.Name}'...");
        Execute(migration.UpSql);
        Record(migration.Name);
        Console.WriteLine($"[Migration] '{migration.Name}' uspješno primijenjena.");
    }

    public void MigrateDown(Migration migration)
    {
        var applied = GetAppliedMigrations();
        if (!applied.Contains(migration.Name))
        {
            Console.WriteLine($"[Migration] '{migration.Name}' nije primijenjena, preskačem.");
            return;
        }

        Console.WriteLine($"[Migration] Reverzno izvršavam '{migration.Name}'...");
        Execute(migration.DownSql);
        Remove(migration.Name);
        Console.WriteLine($"[Migration] '{migration.Name}' uspješno poništena.");
    }

    private void Execute(string sql)
    {
        using var transaction = connection.BeginTransaction();
        try
        {
            using var cmd = new NpgsqlCommand(sql, connection, transaction);
            cmd.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private void Record(string name)
    {
        using var cmd = new NpgsqlCommand(
            $"INSERT INTO {TrackingTable} (name) VALUES (@name);", connection);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();
    }

    private void Remove(string name)
    {
        using var cmd = new NpgsqlCommand(
            $"DELETE FROM {TrackingTable} WHERE name = @name;", connection);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();
    }
}