using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Mapping;

namespace MiniOrm.Mapping;

public static class QueryBuilder
{
    public static string CreateTable(EntityMap map)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"CREATE TABLE IF NOT EXISTS {map.TableName} (");

        var columnDefs = new List<string>();

        foreach (var col in map.Columns)
        {
            var def = new StringBuilder($"  {col.ColumnName} {col.SqlType}");

            if (col.IsPrimaryKey) def.Append(" PRIMARY KEY");
            if (col.IsNotNull) def.Append(" NOT NULL");
            if (col.IsUnique) def.Append(" UNIQUE");
            if (col.Default != null) def.Append($" DEFAULT {col.Default}");

            columnDefs.Add(def.ToString());
        }

        // Foreign key constrainti na kraju
        foreach (var col in map.Columns.Where(c => c.ForeignKeyTable != null))
        {
            columnDefs.Add(
                $"  FOREIGN KEY ({col.ColumnName}) REFERENCES {col.ForeignKeyTable}({col.ForeignKeyColumn})");
        }

        sb.Append(string.Join(",\n", columnDefs));
        sb.AppendLine("\n);");
        return sb.ToString();
    }

    public static string Insert(EntityMap map, out List<string> paramNames)
    {
        var cols = map.Columns.Where(c => !c.AutoIncrement).ToList();
        paramNames = cols.Select(c => $"@{c.ColumnName}").ToList();

        return $"INSERT INTO {map.TableName} " +
               $"({string.Join(", ", cols.Select(c => c.ColumnName))}) " +
               $"VALUES ({string.Join(", ", paramNames)}) " +
               $"RETURNING {map.PrimaryKey.ColumnName};";
    }

    public static string Update(EntityMap map, out List<string> paramNames)
    {
        var cols = map.Columns.Where(c => !c.IsPrimaryKey).ToList();
        paramNames = cols.Select(c => $"@{c.ColumnName}").ToList();

        var setClauses = cols.Select(c => $"{c.ColumnName} = @{c.ColumnName}");
        var pk = map.PrimaryKey;

        return $"UPDATE {map.TableName} SET {string.Join(", ", setClauses)} " +
               $"WHERE {pk.ColumnName} = @{pk.ColumnName};";
    }

    public static string Delete(EntityMap map) =>
        $"DELETE FROM {map.TableName} WHERE {map.PrimaryKey.ColumnName} = @{map.PrimaryKey.ColumnName};";

    public static string SelectAll(EntityMap map, string? whereClause = null, string? orderBy = null)
    {
        var sql = $"SELECT * FROM {map.TableName}";
        if (whereClause != null) sql += $" WHERE {whereClause}";
        if (orderBy != null) sql += $" ORDER BY {orderBy}";
        return sql + ";";
    }
}