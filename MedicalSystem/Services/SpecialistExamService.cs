using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
