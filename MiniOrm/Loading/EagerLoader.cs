using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Linq.Expressions;
using System.Reflection;
using MiniOrm.Attributes;
using MiniOrm.Core;

namespace MiniOrm.Loading;

public static class EagerLoader
{
    /// <summary>
    /// Za svaki entitet u listi, učita povezani entitet i postavi navigation property.
    /// Npr: Load(patients, p => p.Doctor, doctors)
    /// </summary>
    public static void Load<T, TRelated>(
        List<T> entities,
        Expression<Func<T, TRelated?>> navigationExpr,
        DbSet<TRelated> relatedDbSet)
        where T : class, new()
        where TRelated : class, new()
    {
        if (entities.Count == 0) return;

        // Dohvati navigation property (npr. Doctor)
        var navProp = GetProperty(navigationExpr);
        var navAttr = navProp.GetCustomAttribute<NavigationAttribute>()
            ?? throw new InvalidOperationException(
                $"Property '{navProp.Name}' nema [Navigation] atribut.");

        // Dohvati FK property (npr. DoctorId)
        var fkProp = typeof(T).GetProperty(navAttr.ForeignKeyProperty)
            ?? throw new InvalidOperationException(
                $"FK property '{navAttr.ForeignKeyProperty}' nije pronađen na '{typeof(T).Name}'.");

        // Skupi sve FK vrijednosti i učitaj sve povezane entitete odjednom (N+1 izbjegnut)
        var fkValues = entities
            .Select(e => fkProp.GetValue(e))
            .Where(v => v != null)
            .Distinct()
            .ToList();

        if (fkValues.Count == 0) return;

        var allRelated = relatedDbSet.ToList();
        var relatedMap = BuildRelatedMap(allRelated);

        // Postavi navigation property na svaki entitet
        foreach (var entity in entities)
        {
            var fkValue = fkProp.GetValue(entity);
            if (fkValue != null && relatedMap.TryGetValue(fkValue, out var related))
                navProp.SetValue(entity, related);
        }
    }

    private static Dictionary<object, TRelated> BuildRelatedMap<TRelated>(List<TRelated> entities)
        where TRelated : class, new()
    {
        var pkProp = typeof(TRelated)
            .GetProperties()
            .FirstOrDefault(p => p.GetCustomAttribute<Attributes.PrimaryKeyAttribute>() != null)
            ?? throw new InvalidOperationException($"'{typeof(TRelated).Name}' nema [PrimaryKey].");

        return entities.ToDictionary(e => pkProp.GetValue(e)!, e => e);
    }

    private static PropertyInfo GetProperty<T, TValue>(Expression<Func<T, TValue>> expr)
    {
        if (expr.Body is MemberExpression member)
            return (PropertyInfo)member.Member;
        throw new ArgumentException("Izraz mora biti property access (npr. p => p.Doctor).");
    }
}