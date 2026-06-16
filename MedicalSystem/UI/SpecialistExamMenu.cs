using MedicalSystem.Entities;
using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class SpecialistExamMenu(SpecialistExamService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Specijalistički pregledi ──");
        Console.WriteLine("1. Prikaži sve");
        Console.WriteLine("2. Zakaži pregled");
        Console.WriteLine("3. Obriši pregled");
        Console.Write("Odabir: ");

        switch (Console.ReadLine())
        {
            case "1":
                var lista = service.GetAll();
                if (lista.Count == 0) { Console.WriteLine("Nema pregleda."); break; }
                foreach (var e in lista)
                    Console.WriteLine($"  [{e.Id}] {e.ExamType} | " +
                                      $"{e.Patient?.FirstName} {e.Patient?.LastName} | " +
                                      $"dr. {e.Specialist?.LastName} | {e.ScheduledAt:dd.MM.yyyy HH:mm}");
                break;
            case "2":
                Console.Write("ID pacijenta: ");
                if (ConsoleHelper.ReadInt() is not { } pid) { Console.WriteLine("Neispravan unos — očekivan broj."); break; }
                Console.Write("ID specijalista: ");
                if (ConsoleHelper.ReadInt() is not { } sid) { Console.WriteLine("Neispravan unos — očekivan broj."); break; }
                Console.WriteLine("Vrsta (CT/MR/ULTRA/EKG/ECHO/OKO/DERM/DENTA/MAMMO/EEG): ");
                Console.Write("Odabir: "); var tip = Console.ReadLine()!;
                Console.Write("Termin (dd.MM.yyyy HH:mm): ");
                if (ConsoleHelper.ReadDate("dd.MM.yyyy HH:mm") is not { } termin) { Console.WriteLine("Neispravan format datuma — očekivan dd.MM.yyyy HH:mm."); break; }
                service.Add(new SpecialistExam
                {
                    PatientId = pid,
                    SpecialistId = sid,
                    ExamType = tip,
                    ScheduledAt = termin
                });
                Console.WriteLine("Pregled zakazan.");
                break;
            case "3":
                Console.Write("ID pregleda: ");
                if (ConsoleHelper.ReadInt() is not { } eid) { Console.WriteLine("Neispravan unos — očekivan broj."); break; }
                service.Delete(eid);
                Console.WriteLine("Pregled obrisan.");
                break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }
}
