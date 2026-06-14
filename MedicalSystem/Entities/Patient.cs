using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

[Table("patients")]
public class Patient
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("first_name")]
    [NotNull]
    public string FirstName { get; set; } = "";

    [Column("last_name")]
    [NotNull]
    public string LastName { get; set; } = "";

    [Column("oib")]
    [NotNull]
    [Unique]
    public string Oib { get; set; } = "";

    [Column("date_of_birth")]
    [NotNull]
    public DateTime DateOfBirth { get; set; }

    [Column("gender")]
    [NotNull]
    public string Gender { get; set; } = "";

    [Column("residence_address")]
    public string? ResidenceAddress { get; set; }

    [Column("domicile_address")]
    public string? DomicileAddress { get; set; }
}
