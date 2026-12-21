using ClinicApplication.Models;

namespace ClinicApplication.Services
{
    public interface IPatientService
    {
        List<Patient> Search(string? name);
        Patient? GetById(int id);
        Patient? GetWithAppointments(int id);
        void Add(Patient patient);
        bool Update(int id, Patient patient);
        bool Delete(int id);
        bool CanBeDeleted(int id);
        string? CheckRules(Patient patient);
        int Count();
    }
}
