using MedicalSystem.Data;
using MedicalSystem.Entities;
using Npgsql;

namespace MedicalSystem.Services;

public class PatientService(MedicalContext context)
{
    public List<Patient> GetAll() => context.Patients.ToList();

    public Patient? GetById(int id) => context.Patients.Find(id);

    public List<Patient> GetByLastName(string lastName) =>
        context.Patients.Where(p => p.LastName == lastName);

    public void Add(Patient patient)
    {
        try
        {
            context.Patients.Add(patient);
            context.SaveChanges();
        }
        catch (Exception ex) when (ex.InnerException is PostgresException pg)
        {
            if (pg.SqlState == "23505")
                throw new InvalidOperationException($"Pacijent s OIB-om '{patient.Oib}' već postoji.");
            throw;
        }
    }

    public void Update(Patient patient)
    {
        context.Patients.Update(patient);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var patient = GetById(id)
            ?? throw new InvalidOperationException($"Pacijent ID={id} ne postoji.");

        // kaskadano brisanje povezanih entiteta
        foreach (var pr in context.Prescriptions.Where(x => x.PatientId == id))
            context.Prescriptions.Remove(pr);
        foreach (var ex in context.SpecialistExams.Where(x => x.PatientId == id))
            context.SpecialistExams.Remove(ex);
        foreach (var h in context.MedicalHistory.Where(x => x.PatientId == id))
            context.MedicalHistory.Remove(h);
        context.Patients.Remove(patient);
        context.SaveChanges();
    }
}

