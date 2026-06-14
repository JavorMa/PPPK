using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Npgsql;

namespace MiniOrm.Migrations;

public class SchemaInspector(NpgsqlConnection connection)
{
    public List<string> GetExistingTables()
    {
        var tables = new List<string>();
        const string sql = """
            SELECT table_name FROM information_schema.tables
            WHERE table_schema = 'public' AND table_type = 'BASE TABLE';
            """;

        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            tables.Add(reader.GetString(0));

        return tables;
    }

    public List<DbColumn> GetColumns(string tableName)
    {
        var columns = new List<DbColumn>();
        const string sql = """
            SELECT column_name, data_type, is_nullable, column_default
            FROM information_schema.columns
            WHERE table_schema = 'public' AND table_name = @table
            ORDER BY ordinal_position;
            """;

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@table", tableName);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            columns.Add(new DbColumn
            {
                Name = reader.GetString(0),
                DataType = reader.GetString(1),
                IsNullable = reader.GetString(2) == "YES",
                Default = reader.IsDBNull(3) ? null : reader.GetString(3),
            });
        }

        return columns;
    }
}

public class DbColumn
{
    public string Name { get; set; } = "";
    public string DataType { get; set; } = "";
    public bool IsNullable { get; set; }
    public string? Default { get; set; }
}