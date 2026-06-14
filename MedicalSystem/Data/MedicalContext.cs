using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Entities;
using MiniOrm.Core;

namespace MedicalSystem.Data;

public class MedicalContext(string connectionString) : DbContext(connectionString)
{
    public DbSet<Doctor> Doctors { get; set; } = null!;
    public DbSet<Patient> Patients { get; set; } = null!;
    public DbSet<MedicalHistory> MedicalHistory { get; set; } = null!;
    public DbSet<Medication> Medications { get; set; } = null!;
    public DbSet<Prescription> Prescriptions { get; set; } = null!;
    public DbSet<SpecialistExam> SpecialistExams { get; set; } = null!;
}
