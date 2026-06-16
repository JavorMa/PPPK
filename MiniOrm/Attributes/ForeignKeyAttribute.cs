namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class ForeignKeyAttribute(string referencedTable, string referencedColumn = "Id") : Attribute
{
    public string ReferencedTable { get; } = referencedTable;
    public string ReferencedColumn { get; } = referencedColumn;
}
