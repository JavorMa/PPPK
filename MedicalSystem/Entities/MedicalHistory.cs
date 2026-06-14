using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

[Table("medical_history")]
public class MedicalHistory
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("patient_id")]
    [NotNull]
    [ForeignKey("patients")]
    public int PatientId { get; set; }

    [Column("doctor_id")]
    [NotNull]
    [ForeignKey("doctors")]
    public int DoctorId { get; set; }

    [Column("diagnosis")]
    [NotNull]
    public string Diagnosis { get; set; } = "";

    [Column("date_from")]
    [NotNull]
    public DateTime DateFrom { get; set; }

    [Column("date_to")]
    public DateTime? DateTo { get; set; }

    [Navigation("PatientId")]
    public Patient? Patient { get; set; }

    [Navigation("DoctorId")]
    public Doctor? Doctor { get; set; }
}