using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Reflection;

namespace MiniOrm.Core;

public enum EntityState { Added, Modified, Deleted, Unchanged }

public class EntityEntry
{
    public object Entity { get; }
    public EntityState State { get; set; }
    public Dictionary<string, object?> OriginalValues { get; }

    public EntityEntry(object entity, EntityState state)
    {
        Entity = entity;
        State = state;
        OriginalValues = SnapshotProperties(entity);
    }

    private static Dictionary<string, object?> SnapshotProperties(object entity) =>
        entity.GetType()
              .GetProperties(BindingFlags.Public | BindingFlags.Instance)
              .ToDictionary(p => p.Name, p => p.GetValue(entity));

    public IEnumerable<string> GetModifiedProperties()
    {
        foreach (var (name, original) in OriginalValues)
        {
            var current = Entity.GetType().GetProperty(name)?.GetValue(Entity);
            if (!Equals(original, current))
                yield return name;
        }
    }
}

public class ChangeTracker
{
    private readonly List<EntityEntry> _entries = [];

    public IReadOnlyList<EntityEntry> Entries => _entries;

    public void Track(object entity, EntityState state) =>
        _entries.Add(new EntityEntry(entity, state));

    public EntityEntry? GetEntry(object entity) =>
        _entries.FirstOrDefault(e => ReferenceEquals(e.Entity, entity));

    public IEnumerable<EntityEntry> GetByState(EntityState state) =>
        _entries.Where(e => e.State == state);

    public void Clear() => _entries.Clear();
}
