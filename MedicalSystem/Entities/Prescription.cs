using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

[Table("prescriptions")]
public class Prescription
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("patient_id")]
    [NotNull]
    [ForeignKey("patients")]
    public int PatientId { get; set; }

    [Column("medication_id")]
    [NotNull]
    [ForeignKey("medications")]
    public int MedicationId { get; set; }

    [Column("doctor_id")]
    [NotNull]
    [ForeignKey("doctors")]
    public int DoctorId { get; set; }

    [Column("dose")]
    [NotNull]
    public string Dose { get; set; } = "";

    [Column("frequency")]
    [NotNull]
    public string Frequency { get; set; } = "";

    [Column("condition")]
    [NotNull]
    public string Condition { get; set; } = "";

    [Navigation("PatientId")]
    public Patient? Patient { get; set; }

    [Navigation("MedicationId")]
    public Medication? Medication { get; set; }

    [Navigation("DoctorId")]
    public Doctor? Doctor { get; set; }
}
