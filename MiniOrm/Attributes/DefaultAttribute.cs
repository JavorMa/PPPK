using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrm.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class DefaultAttribute(string value) : Attribute
{
    public string Value { get; } = value;
}