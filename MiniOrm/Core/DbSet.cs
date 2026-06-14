using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Linq.Expressions;
using MiniOrm.Expressions;
using MiniOrm.Mapping;
using Npgsql;

namespace MiniOrm.Core;

public class DbSet<T>(NpgsqlConnection connection, ChangeTracker changeTracker) where T : class, new()
{
    private readonly EntityMap _map = EntityMapper.GetMap<T>();

    // ------------------------------------------------------------------ READ

    public List<T> ToList(string? whereClause = null, IEnumerable<NpgsqlParameter>? parameters = null,
                          string? orderBy = null)
    {
        var sql = QueryBuilder.SelectAll(_map, whereClause, orderBy);
        using var cmd = new NpgsqlCommand(sql, connection);

        if (parameters != null)
            foreach (var p in parameters)
                cmd.Parameters.Add(p);

        using var reader = cmd.ExecuteReader();
        var results = new List<T>();

        while (reader.Read())
        {
            var entity = MapRow(reader);
            changeTracker.Track(entity, EntityState.Unchanged);
            results.Add(entity);
        }

        return results;
    }

    public List<T> Where(Expression<Func<T, bool>> predicate)
    {
        var visitor = new WhereExpressionVisitor();
        visitor.Visit(predicate.Body);
        return ToList(visitor.Sql, visitor.Parameters);
    }

    public T? Find(object id)
    {
        var pk = _map.PrimaryKey;
        var param = new NpgsqlParameter("@id", id);
        return ToList($"{pk.ColumnName} = @id", [param]).FirstOrDefault();
    }

    // ----------------------------------------------------------------- WRITE (staged)

    public void Add(T entity)
    {
        changeTracker.Track(entity, EntityState.Added);
    }

    public void Update(T entity)
    {
        var entry = changeTracker.GetEntry(entity);
        if (entry != null)
            entry.State = EntityState.Modified;
        else
            changeTracker.Track(entity, EntityState.Modified);
    }

    public void Remove(T entity)
    {
        var entry = changeTracker.GetEntry(entity);
        if (entry != null)
            entry.State = EntityState.Deleted;
        else
            changeTracker.Track(entity, EntityState.Deleted);
    }

    // ------------------------------------------------- Internally used by DbContext

    internal void ExecuteInsert(T entity)
    {
        var sql = QueryBuilder.Insert(_map, out var paramNames);
        using var cmd = new NpgsqlCommand(sql, connection);

        var cols = _map.Columns.Where(c => !c.AutoIncrement).ToList();
        for (int i = 0; i < cols.Count; i++)
            cmd.Parameters.AddWithValue(paramNames[i], cols[i].Property.GetValue(entity) ?? DBNull.Value);

        var newId = cmd.ExecuteScalar();
        _map.PrimaryKey.Property.SetValue(entity, Convert.ChangeType(newId, _map.PrimaryKey.Property.PropertyType));
    }

    internal void ExecuteUpdate(T entity)
    {
        var sql = QueryBuilder.Update(_map, out var paramNames);
        using var cmd = new NpgsqlCommand(sql, connection);

        var cols = _map.Columns.Where(c => !c.IsPrimaryKey).ToList();
        for (int i = 0; i < cols.Count; i++)
            cmd.Parameters.AddWithValue(paramNames[i], cols[i].Property.GetValue(entity) ?? DBNull.Value);

        cmd.Parameters.AddWithValue($"@{_map.PrimaryKey.ColumnName}",
            _map.PrimaryKey.Property.GetValue(entity)!);

        cmd.ExecuteNonQuery();
    }

    internal void ExecuteDelete(T entity)
    {
        var sql = QueryBuilder.Delete(_map);
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue($"@{_map.PrimaryKey.ColumnName}",
            _map.PrimaryKey.Property.GetValue(entity)!);
        cmd.ExecuteNonQuery();
    }

    // -------------------------------------------- Table creation (migrations)

    public string GetCreateTableSql() => QueryBuilder.CreateTable(_map);

    private T MapRow(NpgsqlDataReader reader)
    {
        var entity = new T();
        foreach (var col in _map.Columns)
        {
            var ordinal = reader.GetOrdinal(col.ColumnName);
            if (reader.IsDBNull(ordinal)) continue;
            var value = reader.GetValue(ordinal);
            col.Property.SetValue(entity, Convert.ChangeType(value,
                Nullable.GetUnderlyingType(col.Property.PropertyType) ?? col.Property.PropertyType));
        }
        return entity;
    }
}
