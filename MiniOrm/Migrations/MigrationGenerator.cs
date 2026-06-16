using MiniOrm.Mapping;
using Npgsql;

namespace MiniOrm.Migrations;

public class MigrationGenerator(NpgsqlConnection connection)
{
    private readonly SchemaInspector _inspector = new(connection);

    public Migration? Generate(string migrationName, IEnumerable<Type> entityTypes)
    {
        var upSql = new List<string>();
        var downSql = new List<string>();

        var existingTables = _inspector.GetExistingTables();

        foreach (var type in entityTypes)
        {
            var map = EntityMapper.GetMap(type);

            if (!existingTables.Contains(map.TableName))
            {
                // Nova tablica — CREATE TABLE
                upSql.Add(QueryBuilder.CreateTable(map));
                downSql.Add($"DROP TABLE IF EXISTS {map.TableName};");
            }
            else
            {
                // Tablica postoji — provjeri stupce 
                var dbColumns    = _inspector.GetColumns(map.TableName);
                var existingCols = dbColumns.Select(c => c.Name).ToHashSet();
                var entityCols   = map.Columns.Select(c => c.ColumnName).ToHashSet();

                foreach (var col in map.Columns)
                {
                    if (existingCols.Contains(col.ColumnName)) continue;

                    var def = $"{col.ColumnName} {col.SqlType}";
                    if (col.IsNotNull) def += " NOT NULL";
                    if (col.Default != null) def += $" DEFAULT {col.Default}";

                    upSql.Add($"ALTER TABLE {map.TableName} ADD COLUMN {def};");
                    downSql.Add($"ALTER TABLE {map.TableName} DROP COLUMN {col.ColumnName};");
                }

                foreach (var dbCol in dbColumns)
                {
                    if (entityCols.Contains(dbCol.Name)) continue;

                    upSql.Add($"ALTER TABLE {map.TableName} DROP COLUMN {dbCol.Name};");
                    downSql.Add($"ALTER TABLE {map.TableName} ADD COLUMN {dbCol.Name} TEXT;");
                }
            }
        }

        if (upSql.Count == 0) return null; // Nema promjena

        return new Migration
        {
            Name = migrationName,
            UpSql = string.Join("\n", upSql),
            DownSql = string.Join("\n", downSql),
        };
    }
}