using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class NavigationAttribute(string foreignKeyProperty) : Attribute
{
    public string ForeignKeyProperty { get; } = foreignKeyProperty;
}
