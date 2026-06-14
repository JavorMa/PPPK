using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Data;
using MedicalSystem.Entities;

namespace MedicalSystem.Services;

public class MedicalHistoryService(MedicalContext context)
{
    public List<MedicalHistory> GetAll()
    {
        var list = context.MedicalHistory.ToList();
        context.LoadRelated(list, h => h.Patient, context.Patients);
        context.LoadRelated(list, h => h.Doctor, context.Doctors);
        return list;
    }

    public void Add(MedicalHistory history)
    {
        context.MedicalHistory.Add(history);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var history = context.MedicalHistory.Find(id)
            ?? throw new InvalidOperationException($"Zapis ID={id} ne postoji.");
        context.MedicalHistory.Remove(history);
        context.SaveChanges();
    }
}
