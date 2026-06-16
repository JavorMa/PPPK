using MedicalSystem.Services;

namespace MedicalSystem.UI;

public class DoctorMenu(DoctorService service)
{
    public void Show()
    {
        Console.WriteLine("\n── Liječnici ──");
        var lijecnici = service.GetAll();
        foreach (var d in lijecnici)
            Console.WriteLine($"  [{d.Id}] dr. {d.FirstName} {d.LastName} | {d.Specialization}");
    }
}
