using ClinicApplication.Models;

namespace ClinicApplication.Repositories
{
    // Repository spécifique aux patients : recherche par nom et historique des rendez-vous.
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        List<Patient> SearchByName(string? name);
        Patient? GetPatientWithAppointments(int id);
    }
}
