namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class PrimaryKeyAttribute : Attribute
{
    public bool AutoIncrement { get; init; } = true;
}
