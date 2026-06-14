using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

[Table("doctors")]
public class Doctor
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("first_name")]
    [NotNull]
    public string FirstName { get; set; } = "";

    [Column("last_name")]
    [NotNull]
    public string LastName { get; set; } = "";

    [Column("specialization")]
    [NotNull]
    public string Specialization { get; set; } = "";
}
