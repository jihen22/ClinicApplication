using ClinicApplication.Data;
using ClinicApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Repositories
{
    // Hérite du CRUD générique et ajoute les requêtes propres aux médecins.
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Eager loading : Include charge la spécialité dans la même requête (JOIN)
        public List<Doctor> GetDoctorsWithSpecialty()
        {
            return _context.Doctors
                .Include(d => d.Specialty)
                .OrderBy(d => d.FullName)
                .ToList();
        }

        // Utilisé avant de supprimer une spécialité
        public bool HasDoctorsInSpecialty(int specialtyId)
        {
            return _context.Doctors.Any(d => d.SpecialtyId == specialtyId);
        }
    }
}
