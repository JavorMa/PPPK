using MedicalSystem.Data;
using MedicalSystem.Entities;

namespace MedicalSystem.Services;

public class DoctorService(MedicalContext context)
{
    public List<Doctor> GetAll() => context.Doctors.ToList();
}
