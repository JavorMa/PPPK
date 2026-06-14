using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Entities;
using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class PatientMenu(PatientService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Pacijenti ──");
        Console.WriteLine("1. Prikaži sve");
        Console.WriteLine("2. Dodaj pacijenta");
        Console.WriteLine("3. Uredi pacijenta");
        Console.WriteLine("4. Obriši pacijenta");
        Console.WriteLine("5. Filtriraj po prezimenu");
        Console.Write("Odabir: ");

        switch (Console.ReadLine())
        {
            case "1": PrikaziSve(); break;
            case "2": Dodaj(); break;
            case "3": Uredi(); break;
            case "4": Obrisi(); break;
            case "5": Filtriraj(); break;
            default: Console.WriteLine("Nepoznata opcija."); break;
        }
    }

    private void PrikaziSve()
    {
        var pacijenti = service.GetAll();
        if (pacijenti.Count == 0) { Console.WriteLine("Nema pacijenata."); return; }
        foreach (var p in pacijenti)
            Console.WriteLine($"  [{p.Id}] {p.FirstName} {p.LastName} | OIB: {p.Oib} | " +
                              $"Spol: {p.Gender} | Rođen: {p.DateOfBirth:dd.MM.yyyy}");
    }

    private void Dodaj()
    {
        var p = new Patient();
        Console.Write("Ime: "); p.FirstName = Console.ReadLine()!;
        Console.Write("Prezime: "); p.LastName = Console.ReadLine()!;
        Console.Write("OIB: "); p.Oib = Console.ReadLine()!;
        Console.Write("Datum rođenja (dd.MM.yyyy): ");
        p.DateOfBirth = DateTime.ParseExact(Console.ReadLine()!, "dd.MM.yyyy", null);
        Console.Write("Spol (M/Ž): "); p.Gender = Console.ReadLine()!;
        Console.Write("Adresa boravišta: "); p.ResidenceAddress = Console.ReadLine();
        Console.Write("Adresa prebivališta: "); p.DomicileAddress = Console.ReadLine();
        service.Add(p);
        Console.WriteLine($"Pacijent dodan (ID={p.Id}).");
    }

    private void Uredi()
    {
        Console.Write("ID pacijenta: ");
        var p = service.GetById(int.Parse(Console.ReadLine()!));
        if (p == null) { Console.WriteLine("Pacijent nije pronađen."); return; }

        Console.Write($"Ime [{p.FirstName}]: ");
        var ime = Console.ReadLine();
        if (!string.IsNullOrEmpty(ime)) p.FirstName = ime;

        Console.Write($"Prezime [{p.LastName}]: ");
        var prezime = Console.ReadLine();
        if (!string.IsNullOrEmpty(prezime)) p.LastName = prezime;

        Console.Write($"Adresa boravišta [{p.ResidenceAddress}]: ");
        var adresa = Console.ReadLine();
        if (!string.IsNullOrEmpty(adresa)) p.ResidenceAddress = adresa;

        service.Update(p);
        Console.WriteLine("Pacijent ažuriran.");
    }

    private void Obrisi()
    {
        Console.Write("ID pacijenta: ");
        service.Delete(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Pacijent obrisan.");
    }

    private void Filtriraj()
    {
        Console.Write("Prezime: ");
        var rezultati = service.GetByLastName(Console.ReadLine()!);
        if (rezultati.Count == 0) { Console.WriteLine("Nema rezultata."); return; }
        foreach (var p in rezultati)
            Console.WriteLine($"  [{p.Id}] {p.FirstName} {p.LastName}");
    }
}
