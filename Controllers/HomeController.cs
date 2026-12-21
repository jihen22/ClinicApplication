using System.Diagnostics;
using ClinicApplication.Models;
using ClinicApplication.Services;
using ClinicApplication.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApplication.Controllers
{
    // Page d'accueil : tableau de bord de la clinique
    public class HomeController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;

        public HomeController(IDoctorService doctorService, IPatientService patientService, IAppointmentService appointmentService)
        {
            _doctorService = doctorService;
            _patientService = patientService;
            _appointmentService = appointmentService;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                DoctorCount = _doctorService.Count(),
                PatientCount = _patientService.Count(),
                AppointmentCount = _appointmentService.Count(),
                TodayAppointments = _appointmentService.GetTodayAppointments(),
                StatsBySpecialty = _appointmentService.GetStatsBySpecialty()
            };
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
