using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrm.Mapping;

public static class TypeMapper
{
    private static readonly Dictionary<Type, string> TypeMap = new()
    {
        { typeof(int),      "INTEGER" },
        { typeof(long),     "BIGINT" },
        { typeof(float),    "FLOAT" },
        { typeof(double),   "FLOAT" },
        { typeof(decimal),  "DECIMAL" },
        { typeof(string),   "TEXT" },
        { typeof(char),     "CHAR(1)" },
        { typeof(bool),     "BOOLEAN" },
        { typeof(DateTime), "TIMESTAMP WITHOUT TIME ZONE" },
        { typeof(DateTimeOffset), "TIMESTAMP WITH TIME ZONE" },
        { typeof(Guid),     "UUID" },
    };

    public static string ToSqlType(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (TypeMap.TryGetValue(underlying, out var sqlType))
            return sqlType;

        throw new NotSupportedException($"Tip '{type.Name}' nije podržan.");
    }

    public static bool IsNullable(Type type) =>
        Nullable.GetUnderlyingType(type) != null;
}
