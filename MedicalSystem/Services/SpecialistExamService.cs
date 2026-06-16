using MedicalSystem.Data;
using MedicalSystem.Entities;

namespace MedicalSystem.Services;

public class SpecialistExamService(MedicalContext context)
{
    public List<SpecialistExam> GetAll()
    {
        var list = context.SpecialistExams.ToList();
        context.LoadRelated(list, e => e.Patient, context.Patients);
        context.LoadRelated(list, e => e.Specialist, context.Doctors);
        return list;
    }

    public void Add(SpecialistExam exam)
    {
        if (context.Patients.Find(exam.PatientId) == null)
            throw new InvalidOperationException($"Pacijent ID={exam.PatientId} ne postoji.");
        if (context.Doctors.Find(exam.SpecialistId) == null)
            throw new InvalidOperationException($"Specijalista ID={exam.SpecialistId} ne postoji.");

        context.SpecialistExams.Add(exam);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var exam = context.SpecialistExams.Find(id)
            ?? throw new InvalidOperationException($"Pregled ID={id} ne postoji.");
        context.SpecialistExams.Remove(exam);
        context.SaveChanges();
    }
}
