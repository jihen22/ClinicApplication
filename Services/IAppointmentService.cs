using ClinicApplication.DTO;
using ClinicApplication.Models;

namespace ClinicApplication.Services
{
    public interface IAppointmentService
    {
        List<Appointment> Search(int? doctorId, DateTime? date);
        Appointment? GetById(int id);
        Appointment? GetWithDetails(int id);
        void Add(Appointment appointment);
        bool Update(int id, Appointment appointment);
        bool Delete(int id);
        string? CheckRules(Appointment appointment);
        List<Appointment> GetTodayAppointments();
        List<SpecialtyStatDto> GetStatsBySpecialty();
        int Count();
    }
}
