using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Entities;
using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class PrescriptionMenu(PrescriptionService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Recepti ──");
        Console.WriteLine("1. Prikaži sve");
        Console.WriteLine("2. Dodaj recept");
        Console.WriteLine("3. Obriši recept");
        Console.Write("Odabir: ");

        switch (Console.ReadLine())
        {
            case "1":
                var lista = service.GetAll();
                if (lista.Count == 0) { Console.WriteLine("Nema recepata."); break; }
                foreach (var r in lista)
                    Console.WriteLine($"  [{r.Id}] {r.Patient?.FirstName} {r.Patient?.LastName} | " +
                                      $"{r.Medication?.Name} {r.Dose} {r.Frequency} | " +
                                      $"Stanje: {r.Condition} | dr. {r.Doctor?.LastName}");
                break;
            case "2":
                Console.Write("ID pacijenta: "); var pid = int.Parse(Console.ReadLine()!);
                Console.Write("ID lijeka: "); var mid = int.Parse(Console.ReadLine()!);
                Console.Write("ID liječnika: "); var did = int.Parse(Console.ReadLine()!);
                Console.Write("Doza (npr. 10mg): "); var dose = Console.ReadLine()!;
                Console.Write("Učestalost: "); var freq = Console.ReadLine()!;
                Console.Write("Stanje: "); var cond = Console.ReadLine()!;
                service.Add(new Prescription
                {
                    PatientId = pid,
                    MedicationId = mid,
                    DoctorId = did,
                    Dose = dose,
                    Frequency = freq,
                    Condition = cond
                });
                Console.WriteLine("Recept dodan.");
                break;
            case "3":
                Console.Write("ID recepta: ");
                service.Delete(int.Parse(Console.ReadLine()!));
                Console.WriteLine("Recept obrisan.");
                break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }
}
