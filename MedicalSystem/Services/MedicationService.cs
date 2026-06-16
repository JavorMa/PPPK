using MedicalSystem.Data;
using MedicalSystem.Entities;
using Npgsql;

namespace MedicalSystem.Services;

public class MedicationService(MedicalContext context)
{
    public List<Medication> GetAll() => context.Medications.ToList();

    public void Add(Medication medication)
    {
        try
        {
            context.Medications.Add(medication);
            context.SaveChanges();
        }
        catch (Exception ex) when (ex.InnerException is PostgresException pg)
        {
            if (pg.SqlState == "23505")
                throw new InvalidOperationException($"Lijek '{medication.Name}' već postoji.");
            throw;
        }
    }

    public void Delete(int id)
    {
        var medication = context.Medications.Find(id)
            ?? throw new InvalidOperationException($"Lijek ID={id} ne postoji.");
        try
        {
            context.Medications.Remove(medication);
            context.SaveChanges();
        }
        catch (Exception ex) when (ex.InnerException is PostgresException pg)
        {
            if (pg.SqlState == "23503")
                throw new InvalidOperationException(
                    $"Lijek '{medication.Name}' se ne može obrisati jer postoje recepti koji ga koriste.");
            throw;
        }
    }
}
