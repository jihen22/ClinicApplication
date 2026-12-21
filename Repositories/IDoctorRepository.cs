using ClinicApplication.Models;

namespace ClinicApplication.Repositories
{
    // Repository spécifique : ajoute les requêtes qui utilisent la relation Doctor -> Specialty.
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        List<Doctor> GetDoctorsWithSpecialty();
        bool HasDoctorsInSpecialty(int specialtyId);
    }
}
