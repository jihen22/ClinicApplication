using ClinicApplication.DTO;
using ClinicApplication.Models;

namespace ClinicApplication.Repositories
{
    // Repository spécifique aux rendez-vous : filtres, vérifications et statistiques (LINQ).
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        List<Appointment> Search(int? doctorId, DateTime? date);
        Appointment? GetAppointmentWithDetails(int id);
        List<Appointment> GetAppointmentsOfDay(DateTime day);
        bool DoctorIsBusy(int doctorId, DateTime date, int excludedAppointmentId);
        bool DoctorHasAppointments(int doctorId);
        bool PatientHasAppointments(int patientId);
        List<SpecialtyStatDto> CountBySpecialty();
    }
}
