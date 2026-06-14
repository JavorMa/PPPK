using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrm.Core;

public abstract class DbContext : IDisposable
{
    private readonly NpgsqlConnection _connection;
    protected readonly ChangeTracker ChangeTracker = new();

    protected DbContext(string connectionString)
    {
        _connection = new NpgsqlConnection(connectionString);
        _connection.Open();
        InitializeDbSets();
    }

    // Automatski pronalazi sve DbSet<T> propertyje i inicijalizira ih
    private void InitializeDbSets()
    {
        foreach (var prop in GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.PropertyType.IsGenericType) continue;
            if (prop.PropertyType.GetGenericTypeDefinition() != typeof(DbSet<>)) continue;

            var entityType = prop.PropertyType.GetGenericArguments()[0];
            var dbSetType = typeof(DbSet<>).MakeGenericType(entityType);
            var instance = Activator.CreateInstance(dbSetType, _connection, ChangeTracker);
            prop.SetValue(this, instance);
        }
    }

    public void SaveChanges()
    {
        using var transaction = _connection.BeginTransaction();
        try
        {
            foreach (var entry in ChangeTracker.Entries)
            {
                var dbSet = GetDbSetFor(entry.Entity.GetType());
                if (dbSet == null) continue;

                switch (entry.State)
                {
                    case EntityState.Added:
                        InvokeDbSetMethod(dbSet, "ExecuteInsert", entry.Entity);
                        break;
                    case EntityState.Modified:
                        InvokeDbSetMethod(dbSet, "ExecuteUpdate", entry.Entity);
                        break;
                    case EntityState.Deleted:
                        InvokeDbSetMethod(dbSet, "ExecuteDelete", entry.Entity);
                        break;
                }
            }

            transaction.Commit();
            ChangeTracker.Clear();
        }
        catch
        {
            transaction.Rollback();
            ChangeTracker.Clear(); 
            throw;
        }
    }

    public void EnsureCreated()
    {
        foreach (var prop in GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.PropertyType.IsGenericType) continue;
            if (prop.PropertyType.GetGenericTypeDefinition() != typeof(DbSet<>)) continue;

            var dbSet = prop.GetValue(this)!;
            var sql = (string)dbSet.GetType().GetMethod("GetCreateTableSql")!.Invoke(dbSet, null)!;

            using var cmd = new NpgsqlCommand(sql, _connection);
            cmd.ExecuteNonQuery();
        }
    }

    private object? GetDbSetFor(Type entityType)
    {
        foreach (var prop in GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.PropertyType.IsGenericType) continue;
            if (prop.PropertyType.GetGenericArguments()[0] == entityType)
                return prop.GetValue(this);
        }
        return null;
    }

    private static void InvokeDbSetMethod(object dbSet, string method, object entity)
    {
        dbSet.GetType()
             .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!
             .Invoke(dbSet, [entity]);
    }

    public void LoadRelated<T, TRelated>(
    List<T> entities,
    Expression<Func<T, TRelated?>> navigationExpr,
    DbSet<TRelated> relatedDbSet)
    where T : class, new()
    where TRelated : class, new()
    {
        Loading.EagerLoader.Load(entities, navigationExpr, relatedDbSet);
    }

    public void Dispose() => _connection.Dispose();
}
