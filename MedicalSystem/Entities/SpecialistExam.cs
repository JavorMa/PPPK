using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiniOrm.Attributes;

namespace MedicalSystem.Entities;

public enum ExamType { CT, MR, ULTRA, EKG, ECHO, OKO, DERM, DENTA, MAMMO, EEG }

[Table("specialist_exams")]
public class SpecialistExam
{
    [PrimaryKey]
    public int Id { get; set; }

    [Column("patient_id")]
    [NotNull]
    [ForeignKey("patients")]
    public int PatientId { get; set; }

    [Column("specialist_id")]
    [NotNull]
    [ForeignKey("doctors")]
    public int SpecialistId { get; set; }

    [Column("exam_type")]
    [NotNull]
    public string ExamType { get; set; } = "";

    [Column("scheduled_at")]
    [NotNull]
    public DateTime ScheduledAt { get; set; }

    [Navigation("PatientId")]
    public Patient? Patient { get; set; }

    [Navigation("SpecialistId")]
    public Doctor? Specialist { get; set; }
}
