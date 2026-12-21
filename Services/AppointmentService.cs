using ClinicApplication.DTO;
using ClinicApplication.Models;
using ClinicApplication.Repositories;

namespace ClinicApplication.Services
{
    // Logique métier des rendez-vous : c'est ici que sont les règles de prise de rendez-vous
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public List<Appointment> Search(int? doctorId, DateTime? date)
        {
            return _repository.Search(doctorId, date);
        }

        public Appointment? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Appointment? GetWithDetails(int id)
        {
            return _repository.GetAppointmentWithDetails(id);
        }

        public void Add(Appointment appointment)
        {
            _repository.Add(appointment);
        }

        public bool Update(int id, Appointment appointment)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return false;
            }

            existing.AppointmentDate = appointment.AppointmentDate;
            existing.Reason = appointment.Reason;
            existing.DoctorId = appointment.DoctorId;
            existing.PatientId = appointment.PatientId;
            _repository.Update(existing);
            return true;
        }

        public bool Delete(int id)
        {
            var appointment = _repository.GetById(id);
            if (appointment == null)
            {
                return false;
            }

            _repository.Delete(appointment);
            return true;
        }

        // Règles métier vérifiées avant d'enregistrer un rendez-vous.
        // Retourne un message d'erreur, ou null si le rendez-vous est valide.
        public string? CheckRules(Appointment appointment)
        {
            if (appointment.AppointmentDate < DateTime.Now)
            {
                return "Un rendez-vous ne peut pas être fixé dans le passé.";
            }

            int hour = appointment.AppointmentDate.Hour;
            if (hour < 8 || hour >= 18)
            {
                return "La clinique reçoit les patients entre 8h00 et 18h00.";
            }

            // Id vaut 0 pour un nouveau rendez-vous, donc aucun rendez-vous n'est exclu
            if (_repository.DoctorIsBusy(appointment.DoctorId, appointment.AppointmentDate, appointment.Id))
            {
                return "Ce médecin a déjà un rendez-vous à moins de 30 minutes de cet horaire.";
            }

            return null;
        }

        public List<Appointment> GetTodayAppointments()
        {
            return _repository.GetAppointmentsOfDay(DateTime.Today);
        }

        public List<SpecialtyStatDto> GetStatsBySpecialty()
        {
            return _repository.CountBySpecialty();
        }

        public int Count()
        {
            return _repository.Count();
        }
    }
}
