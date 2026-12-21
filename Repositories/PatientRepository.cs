using ClinicApplication.Data;
using ClinicApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        private readonly ApplicationDbContext _context;

        public PatientRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Si name est vide, on retourne tous les patients.
        // La requête n'est exécutée qu'au ToList() (exécution différée).
        public List<Patient> SearchByName(string? name)
        {
            var query = _context.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p => p.FullName.Contains(name));
            }

            return query.OrderBy(p => p.FullName).ToList();
        }

        // Include + ThenInclude : patient -> ses rendez-vous -> le médecin de chaque rendez-vous
        public Patient? GetPatientWithAppointments(int id)
        {
            return _context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}
