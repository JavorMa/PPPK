

using MedicalSystem.Data;
using MedicalSystem.Infrastructure;
using MedicalSystem.Services;
using MedicalSystem.UI;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

var connString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string nije pronađen.");

using var context = new MedicalContext(connString);

new AppInitializer(context, connString).Initialize();

var patientService = new PatientService(context);
var doctorService = new DoctorService(context);
var historyService = new MedicalHistoryService(context);
var medicationService = new MedicationService(context);
var prescriptionService = new PrescriptionService(context);
var examService = new SpecialistExamService(context);

var menu = new ConsoleMenu(
    new PatientMenu(patientService),
    new DoctorMenu(doctorService),
    new MedicalHistoryMenu(historyService),
    new MedicationMenu(medicationService),
    new PrescriptionMenu(prescriptionService),
    new SpecialistExamMenu(examService)
);

menu.Run();