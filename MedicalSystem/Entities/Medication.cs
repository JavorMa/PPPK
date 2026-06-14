using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

[Table("medications")]
public class Medication
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("name")]
    [NotNull]
    [Unique]
    public string Name { get; set; } = "";

    [Column("description")]
    public string? Description { get; set; }
}
