namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class DefaultAttribute(string value) : Attribute
{
    public string Value { get; } = value;
}