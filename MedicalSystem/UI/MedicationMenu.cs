using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Entities;
using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class MedicationMenu(MedicationService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Lijekovi ──");
        Console.WriteLine("1. Prikaži sve");
        Console.WriteLine("2. Dodaj lijek");
        Console.WriteLine("3. Obriši lijek");
        Console.Write("Odabir: ");

        switch (Console.ReadLine())
        {
            case "1":
                var lista = service.GetAll();
                if (lista.Count == 0) { Console.WriteLine("Nema lijekova."); break; }
                foreach (var m in lista)
                    Console.WriteLine($"  [{m.Id}] {m.Name} | {m.Description}");
                break;
            case "2":
                Console.Write("Naziv: "); var name = Console.ReadLine()!;
                Console.Write("Opis: "); var desc = Console.ReadLine();
                service.Add(new Medication { Name = name, Description = desc });
                Console.WriteLine("Lijek dodan.");
                break;
            case "3":
                Console.Write("ID lijeka: ");
                service.Delete(int.Parse(Console.ReadLine()!));
                Console.WriteLine("Lijek obrisan.");
                break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }
}
