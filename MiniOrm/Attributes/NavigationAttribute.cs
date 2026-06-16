namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class NavigationAttribute(string foreignKeyProperty) : Attribute
{
    public string ForeignKeyProperty { get; } = foreignKeyProperty;
}
