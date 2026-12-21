using ClinicApplication.Models;
using ClinicApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApplication.Controllers
{
    // CRUD des spécialités. Le contrôleur reçoit la requête, appelle le service
    // et renvoie la vue : il ne contient pas de logique métier.
    public class SpecialtyController : Controller
    {
        private readonly ISpecialtyService _service;

        public SpecialtyController(ISpecialtyService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Specialty specialty)
        {
            if (_service.NameExists(specialty.Name ?? "", 0))
            {
                ModelState.AddModelError("Name", "Cette spécialité existe déjà.");
            }

            if (!ModelState.IsValid)
            {
                return View(specialty);
            }

            _service.Add(specialty);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var specialty = _service.GetById(id);
            if (specialty == null)
            {
                return NotFound();
            }
            return View(specialty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Specialty specialty)
        {
            if (id != specialty.Id)
            {
                return NotFound();
            }

            if (_service.NameExists(specialty.Name ?? "", id))
            {
                ModelState.AddModelError("Name", "Cette spécialité existe déjà.");
            }

            if (!ModelState.IsValid)
            {
                return View(specialty);
            }

            if (!_service.Update(id, specialty))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // Affiche la page de confirmation
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var specialty = _service.GetById(id);
            if (specialty == null)
            {
                return NotFound();
            }
            return View(specialty);
        }

        // Supprime après confirmation, sauf si des médecins utilisent encore la spécialité
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var specialty = _service.GetById(id);
            if (specialty == null)
            {
                return NotFound();
            }

            if (!_service.CanBeDeleted(id))
            {
                ViewBag.Error = "Impossible de supprimer : des médecins appartiennent à cette spécialité.";
                return View("Delete", specialty);
            }

            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
