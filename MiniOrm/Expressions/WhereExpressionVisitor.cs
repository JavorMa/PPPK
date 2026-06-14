using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Npgsql;

namespace MiniOrm.Expressions;

public class WhereExpressionVisitor : ExpressionVisitor
{
    private readonly StringBuilder _sql = new();
    private readonly List<NpgsqlParameter> _params = [];
    private int _paramCounter = 0;

    public string Sql => _sql.ToString();
    public IReadOnlyList<NpgsqlParameter> Parameters => _params;

    protected override Expression VisitBinary(BinaryExpression node)
    {
        _sql.Append('(');
        Visit(node.Left);

        _sql.Append(node.NodeType switch
        {
            ExpressionType.Equal => " = ",
            ExpressionType.NotEqual => " != ",
            ExpressionType.GreaterThan => " > ",
            ExpressionType.GreaterThanOrEqual => " >= ",
            ExpressionType.LessThan => " < ",
            ExpressionType.LessThanOrEqual => " <= ",
            ExpressionType.AndAlso => " AND ",
            ExpressionType.OrElse => " OR ",
            _ => throw new NotSupportedException($"Operator '{node.NodeType}' nije podržan.")
        });

        Visit(node.Right);
        _sql.Append(')');
        return node;
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        if (node.Expression is ParameterExpression)
        {
            // Traži @Column atribut za pravi naziv stupca
            var prop = node.Member as System.Reflection.PropertyInfo;
            var colAttr = prop?.GetCustomAttribute<MiniOrm.Attributes.ColumnAttribute>();
            _sql.Append(colAttr?.Name ?? node.Member.Name.ToLower());
        }
        else
        {
            var value = GetValue(node);
            AddParam(value);
        }
        return node;
    }

    protected override Expression VisitConstant(ConstantExpression node)
    {
        AddParam(node.Value);
        return node;
    }

    private void AddParam(object? value)
    {
        var name = $"@p{_paramCounter++}";
        _sql.Append(name);
        _params.Add(new NpgsqlParameter(name, value ?? DBNull.Value));
    }

    private static object? GetValue(MemberExpression member)
    {
        var lambda = Expression.Lambda(member);
        return lambda.Compile().DynamicInvoke();
    }
}
