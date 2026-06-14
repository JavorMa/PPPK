using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Data;
using MedicalSystem.Entities;

namespace MedicalSystem.Services;

public class MedicationService(MedicalContext context)
{
    public List<Medication> GetAll() => context.Medications.ToList();

    public void Add(Medication medication)
    {
        context.Medications.Add(medication);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var medication = context.Medications.Find(id)
            ?? throw new InvalidOperationException($"Lijek ID={id} ne postoji.");
        context.Medications.Remove(medication);
        context.SaveChanges();
    }
}
