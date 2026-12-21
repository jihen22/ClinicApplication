using ClinicApplication.Models;
using ClinicApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicApplication.Controllers
{
    // CRUD des médecins
    public class DoctorController : Controller
    {
        private readonly IDoctorService _service;
        private readonly ISpecialtyService _specialtyService;

        public DoctorController(IDoctorService service, ISpecialtyService specialtyService)
        {
            _service = service;
            _specialtyService = specialtyService;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadSpecialties();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
            {
                LoadSpecialties();
                return View(doctor);
            }

            _service.Add(doctor);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var doctor = _service.GetById(id);
            if (doctor == null)
            {
                return NotFound();
            }
            LoadSpecialties();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                LoadSpecialties();
                return View(doctor);
            }

            if (!_service.Update(id, doctor))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var doctor = _service.GetById(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = _service.GetById(id);
            if (doctor == null)
            {
                return NotFound();
            }

            if (!_service.CanBeDeleted(id))
            {
                ViewBag.Error = "Impossible de supprimer : ce médecin a des rendez-vous.";
                return View("Delete", doctor);
            }

            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // Prépare la liste déroulante des spécialités (ViewBag + SelectListItem)
        private void LoadSpecialties()
        {
            ViewBag.Specialties = _specialtyService.GetAll().Select(s => new SelectListItem
            {
                Text = s.Name,
                Value = s.Id.ToString()
            });
        }
    }
}
