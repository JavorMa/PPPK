using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Entities;
using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class MedicalHistoryMenu(MedicalHistoryService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Povijest bolesti ──");
        Console.WriteLine("1. Prikaži sve");
        Console.WriteLine("2. Dodaj zapis");
        Console.WriteLine("3. Obriši zapis");
        Console.Write("Odabir: ");

        switch (Console.ReadLine())
        {
            case "1": PrikaziSve(); break;
            case "2": Dodaj(); break;
            case "3": Obrisi(); break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }

    private void PrikaziSve()
    {
        var lista = service.GetAll();
        if (lista.Count == 0) { Console.WriteLine("Nema zapisa."); return; }
        foreach (var h in lista)
            Console.WriteLine($"  [{h.Id}] {h.Diagnosis} | " +
                              $"Pacijent: {h.Patient?.FirstName} {h.Patient?.LastName} | " +
                              $"Liječnik: dr. {h.Doctor?.LastName} | " +
                              $"{h.DateFrom:dd.MM.yyyy} – {(h.DateTo.HasValue ? h.DateTo.Value.ToString("dd.MM.yyyy") : "/")}");
    }

    private void Dodaj()
    {
        Console.Write("ID pacijenta: "); var pid = int.Parse(Console.ReadLine()!);
        Console.Write("ID liječnika: "); var did = int.Parse(Console.ReadLine()!);
        Console.Write("Dijagnoza: "); var diag = Console.ReadLine()!;
        Console.Write("Datum od (dd.MM.yyyy): ");
        var from = DateTime.ParseExact(Console.ReadLine()!, "dd.MM.yyyy", null);
        Console.Write("Datum do (dd.MM.yyyy, Enter za prazno): ");
        var toStr = Console.ReadLine();
        DateTime? to = string.IsNullOrEmpty(toStr) ? null
                       : DateTime.ParseExact(toStr, "dd.MM.yyyy", null);

        service.Add(new MedicalHistory
        {
            PatientId = pid,
            DoctorId = did,
            Diagnosis = diag,
            DateFrom = from,
            DateTo = to
        });
        Console.WriteLine("Zapis dodan.");
    }

    private void Obrisi()
    {
        Console.Write("ID zapisa: ");
        service.Delete(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Zapis obrisan.");
    }
}
