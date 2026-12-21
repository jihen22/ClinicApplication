using ClinicApplication.Models;
using ClinicApplication.Services;
using ClinicApplication.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicApplication.Controllers
{
    // Gestion des rendez-vous : liste filtrée, prise, modification et annulation
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _service;
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;

        public AppointmentController(IAppointmentService service, IDoctorService doctorService, IPatientService patientService)
        {
            _service = service;
            _doctorService = doctorService;
            _patientService = patientService;
        }

        // Les filtres arrivent par l'URL : /Appointment?doctorId=2&date=2027-01-11
        public IActionResult Index(int? doctorId, DateTime? date)
        {
            var model = new AppointmentListViewModel
            {
                Appointments = _service.Search(doctorId, date),
                DoctorId = doctorId,
                Date = date
            };
            LoadLists();
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadLists();
            // Valeur proposée par défaut : demain à 9h00
            var appointment = new Appointment { AppointmentDate = DateTime.Today.AddDays(1).AddHours(9) };
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            // Les règles métier ne sont vérifiées que si les champs eux-mêmes sont valides
            if (ModelState.IsValid)
            {
                string? error = _service.CheckRules(appointment);
                if (error != null)
                {
                    ModelState.AddModelError("", error);
                }
            }

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(appointment);
            }

            _service.Add(appointment);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var appointment = _service.GetById(id);
            if (appointment == null)
            {
                return NotFound();
            }
            LoadLists();
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                string? error = _service.CheckRules(appointment);
                if (error != null)
                {
                    ModelState.AddModelError("", error);
                }
            }

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(appointment);
            }

            if (!_service.Update(id, appointment))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // Page de confirmation : on charge le médecin et le patient pour les afficher
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var appointment = _service.GetWithDetails(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_service.Delete(id))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // Prépare les listes déroulantes des médecins et des patients
        private void LoadLists()
        {
            ViewBag.Doctors = _doctorService.GetAll().Select(d => new SelectListItem
            {
                Text = d.FullName + " (" + d.Specialty?.Name + ")",
                Value = d.Id.ToString()
            });

            ViewBag.Patients = _patientService.Search(null).Select(p => new SelectListItem
            {
                Text = p.FullName,
                Value = p.Id.ToString()
            });
        }
    }
}
