using ClinicApplication.Models;

namespace ClinicApplication.Services
{
    public interface IDoctorService
    {
        List<Doctor> GetAll();
        Doctor? GetById(int id);
        void Add(Doctor doctor);
        bool Update(int id, Doctor doctor);
        bool Delete(int id);
        bool CanBeDeleted(int id);
        int Count();
    }
}
