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
        Console.Write("ID pacijenta: ");
        if (ConsoleHelper.ReadInt() is not { } pid) { Console.WriteLine("Neispravan unos — očekivan broj."); return; }
        Console.Write("ID liječnika: ");
        if (ConsoleHelper.ReadInt() is not { } did) { Console.WriteLine("Neispravan unos — očekivan broj."); return; }
        Console.Write("Dijagnoza: "); var diag = Console.ReadLine()!;
        Console.Write("Datum od (dd.MM.yyyy): ");
        if (ConsoleHelper.ReadDate() is not { } from) { Console.WriteLine("Neispravan format datuma — očekivan dd.MM.yyyy."); return; }
        Console.Write("Datum do (dd.MM.yyyy, Enter za prazno): ");
        var toInput = Console.ReadLine();
        DateTime? to = null;
        if (!string.IsNullOrEmpty(toInput))
        {
            to = ConsoleHelper.ParseDate(toInput);
            if (to == null) { Console.WriteLine("Neispravan format datuma — očekivan dd.MM.yyyy."); return; }
        }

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
        if (ConsoleHelper.ReadInt() is not { } hid) { Console.WriteLine("Neispravan unos — očekivan broj."); return; }
        service.Delete(hid);
        Console.WriteLine("Zapis obrisan.");
    }
}
