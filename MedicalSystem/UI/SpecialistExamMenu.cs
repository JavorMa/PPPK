using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                Console.Write("ID pacijenta: "); var pid = int.Parse(Console.ReadLine()!);
                Console.Write("ID specijalista: "); var sid = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Vrsta (CT/MR/ULTRA/EKG/ECHO/OKO/DERM/DENTA/MAMMO/EEG): ");
                Console.Write("Odabir: "); var tip = Console.ReadLine()!;
                Console.Write("Termin (dd.MM.yyyy HH:mm): ");
                var termin = DateTime.ParseExact(Console.ReadLine()!, "dd.MM.yyyy HH:mm", null);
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
                service.Delete(int.Parse(Console.ReadLine()!));
                Console.WriteLine("Pregled obrisan.");
                break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }
}
