using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class ConsoleMenu(
    PatientMenu patientMenu,
    DoctorMenu doctorMenu,
    MedicalHistoryMenu historyMenu,
    MedicationMenu medicationMenu,
    PrescriptionMenu prescriptionMenu,
    SpecialistExamMenu examMenu)
{
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n╔══════════════════════════════╗");
            Console.WriteLine("║     MEDICINSKI SUSTAV        ║");
            Console.WriteLine("╠══════════════════════════════╣");
            Console.WriteLine("║ 1. Pacijenti                 ║");
            Console.WriteLine("║ 2. Liječnici                 ║");
            Console.WriteLine("║ 3. Povijest bolesti          ║");
            Console.WriteLine("║ 4. Lijekovi                  ║");
            Console.WriteLine("║ 5. Recepti                   ║");
            Console.WriteLine("║ 6. Specijalistički pregledi  ║");
            Console.WriteLine("║ 0. Izlaz                     ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.Write("Odabir: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1": patientMenu.Show(); break;
                    case "2": doctorMenu.Show(); break;
                    case "3": historyMenu.Show(); break;
                    case "4": medicationMenu.Show(); break;
                    case "5": prescriptionMenu.Show(); break;
                    case "6": examMenu.Show(); break;
                    case "0": return;
                    default: Console.WriteLine("Nepoznata opcija."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Greška] {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
