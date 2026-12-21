using ClinicApplication.Models;
using ClinicApplication.Repositories;

namespace ClinicApplication.Services
{
    // Logique métier des médecins
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repository;
        private readonly IAppointmentRepository _appointmentRepository;

        public DoctorService(IDoctorRepository repository, IAppointmentRepository appointmentRepository)
        {
            _repository = repository;
            _appointmentRepository = appointmentRepository;
        }

        // Liste avec la spécialité chargée (pour afficher son nom dans le tableau)
        public List<Doctor> GetAll()
        {
            return _repository.GetDoctorsWithSpecialty();
        }

        public Doctor? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Doctor doctor)
        {
            _repository.Add(doctor);
        }

        public bool Update(int id, Doctor doctor)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return false;
            }

            existing.FullName = doctor.FullName;
            existing.Phone = doctor.Phone;
            existing.SpecialtyId = doctor.SpecialtyId;
            _repository.Update(existing);
            return true;
        }

        public bool Delete(int id)
        {
            var doctor = _repository.GetById(id);
            if (doctor == null)
            {
                return false;
            }

            _repository.Delete(doctor);
            return true;
        }

        // Règle métier : on ne supprime pas un médecin qui a des rendez-vous (historique)
        public bool CanBeDeleted(int id)
        {
            return !_appointmentRepository.DoctorHasAppointments(id);
        }

        public int Count()
        {
            return _repository.Count();
        }
    }
}
