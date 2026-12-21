using ClinicApplication.Models;
using ClinicApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApplication.Controllers
{
    // CRUD des patients + recherche par nom + historique des rendez-vous
    public class PatientController : Controller
    {
        private readonly IPatientService _service;

        public PatientController(IPatientService service)
        {
            _service = service;
        }

        // search vient de l'URL : /Patient?search=sarra
        public IActionResult Index(string? search)
        {
            ViewBag.Search = search;
            return View(_service.Search(search));
        }

        // Fiche patient avec la liste de ses rendez-vous
        public IActionResult Details(int id)
        {
            var patient = _service.GetWithAppointments(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Patient patient)
        {
            string? error = _service.CheckRules(patient);
            if (error != null)
            {
                ModelState.AddModelError("BirthDate", error);
            }

            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            _service.Add(patient);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var patient = _service.GetById(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Patient patient)
        {
            if (id != patient.Id)
            {
                return NotFound();
            }

            string? error = _service.CheckRules(patient);
            if (error != null)
            {
                ModelState.AddModelError("BirthDate", error);
            }

            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            if (!_service.Update(id, patient))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var patient = _service.GetById(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var patient = _service.GetById(id);
            if (patient == null)
            {
                return NotFound();
            }

            if (!_service.CanBeDeleted(id))
            {
                ViewBag.Error = "Impossible de supprimer : ce patient a des rendez-vous.";
                return View("Delete", patient);
            }

            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
