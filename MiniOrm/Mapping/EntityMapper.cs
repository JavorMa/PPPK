using System.Reflection;
using MiniOrm.Attributes;

namespace MiniOrm.Mapping;

public class ColumnDefinition
{
    public string ColumnName { get; set; } = "";
    public PropertyInfo Property { get; set; } = null!;
    public string SqlType { get; set; } = "";
    public bool IsPrimaryKey { get; set; }
    public bool AutoIncrement { get; set; }
    public bool IsNotNull { get; set; }
    public bool IsUnique { get; set; }
    public string? Default { get; set; }
    public string? ForeignKeyTable { get; set; }
    public string? ForeignKeyColumn { get; set; }
}

public class EntityMap
{
    public string TableName { get; set; } = "";
    public List<ColumnDefinition> Columns { get; set; } = [];
    public ColumnDefinition PrimaryKey => Columns.First(c => c.IsPrimaryKey);
}

public static class EntityMapper
{
    private static readonly Dictionary<Type, EntityMap> _cache = new();

    public static EntityMap GetMap<T>() => GetMap(typeof(T));

    public static EntityMap GetMap(Type type)
    {
        if (_cache.TryGetValue(type, out var cached)) return cached;

        var tableAttr = type.GetCustomAttribute<TableAttribute>()
            ?? throw new InvalidOperationException($"Klasa '{type.Name}' nema [Table] atribut.");

        var columns = new List<ColumnDefinition>();

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            // Navigation properties (klase koje nisu primitivni tipovi) preskačemo
            var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            if (propType.IsClass && propType != typeof(string))
                continue;

            var pkAttr = prop.GetCustomAttribute<PrimaryKeyAttribute>();
            var colAttr = prop.GetCustomAttribute<ColumnAttribute>();
            var fkAttr = prop.GetCustomAttribute<ForeignKeyAttribute>();

            columns.Add(new ColumnDefinition
            {
                Property = prop,
                ColumnName = colAttr?.Name ?? prop.Name.ToLower(),
                SqlType = pkAttr?.AutoIncrement == true ? "SERIAL" : TypeMapper.ToSqlType(prop.PropertyType),
                IsPrimaryKey = pkAttr != null,
                AutoIncrement = pkAttr?.AutoIncrement ?? false,
                IsNotNull = prop.GetCustomAttribute<NotNullAttribute>() != null,
                IsUnique = prop.GetCustomAttribute<UniqueAttribute>() != null,
                Default = prop.GetCustomAttribute<DefaultAttribute>()?.Value,
                ForeignKeyTable = fkAttr?.ReferencedTable,
                ForeignKeyColumn = fkAttr?.ReferencedColumn,
            });
        }

        var map = new EntityMap { TableName = tableAttr.Name, Columns = columns };
        _cache[type] = map;
        return map;
    }
}
