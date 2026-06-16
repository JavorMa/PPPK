using MedicalSystem.Data;
using MedicalSystem.Entities;

namespace MedicalSystem.Services;

public class PrescriptionService(MedicalContext context)
{
    public List<Prescription> GetAll()
    {
        var list = context.Prescriptions.ToList();
        context.LoadRelated(list, p => p.Patient, context.Patients);
        context.LoadRelated(list, p => p.Medication, context.Medications);
        context.LoadRelated(list, p => p.Doctor, context.Doctors);
        return list;
    }

    public void Add(Prescription prescription)
    {
        if (context.Patients.Find(prescription.PatientId) == null)
            throw new InvalidOperationException($"Pacijent ID={prescription.PatientId} ne postoji.");
        if (context.Medications.Find(prescription.MedicationId) == null)
            throw new InvalidOperationException($"Lijek ID={prescription.MedicationId} ne postoji.");
        if (context.Doctors.Find(prescription.DoctorId) == null)
            throw new InvalidOperationException($"Liječnik ID={prescription.DoctorId} ne postoji.");

        context.Prescriptions.Add(prescription);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var prescription = context.Prescriptions.Find(id)
            ?? throw new InvalidOperationException($"Recept ID={id} ne postoji.");
        context.Prescriptions.Remove(prescription);
        context.SaveChanges();
    }
}
