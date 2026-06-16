using MedicalSystem.Data;
using MedicalSystem.Entities;
using MiniOrm.Migrations;
using Npgsql;

namespace MedicalSystem.Infrastructure;

public class AppInitializer(MedicalContext context, string connectionString)
{
    public void Initialize()
    {
        RunMigrations();
        SeedDoctors();
    }

    private void RunMigrations()
    {
        using var conn = GetConnection();
        var runner = new MigrationRunner(conn);
        var generator = new MigrationGenerator(conn);

        runner.EnsureTrackingTable();

        var migration = generator.Generate("InitialCreate", [
            typeof(Doctor), typeof(Patient), typeof(MedicalHistory),
            typeof(Medication), typeof(Prescription), typeof(SpecialistExam)
        ]);

        if (migration != null)
            runner.MigrateUp(migration);
        else
            Console.WriteLine("[Migration] Nema promjena u shemi.");
    }

    private void SeedDoctors()
    {
        if (context.Doctors.ToList().Count > 0) return;

        context.Doctors.Add(new Doctor { FirstName = "Ana", LastName = "Kovač", Specialization = "Kardiologija" });
        context.Doctors.Add(new Doctor { FirstName = "Ivan", LastName = "Horvat", Specialization = "Neurologija" });
        context.Doctors.Add(new Doctor { FirstName = "Maja", LastName = "Novak", Specialization = "Pedijatrija" });
        context.SaveChanges();
        Console.WriteLine("[Seed] Liječnici dodani.");
    }

    private NpgsqlConnection GetConnection()
    {
        var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        return conn;
    }
}
