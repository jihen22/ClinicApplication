using ClinicApplication.Models;
using ClinicApplication.Repositories;

namespace ClinicApplication.Services
{
    // Logique métier des patients
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;
        private readonly IAppointmentRepository _appointmentRepository;

        public PatientService(IPatientRepository repository, IAppointmentRepository appointmentRepository)
        {
            _repository = repository;
            _appointmentRepository = appointmentRepository;
        }

        public List<Patient> Search(string? name)
        {
            return _repository.SearchByName(name);
        }

        public Patient? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Patient? GetWithAppointments(int id)
        {
            return _repository.GetPatientWithAppointments(id);
        }

        public void Add(Patient patient)
        {
            _repository.Add(patient);
        }

        public bool Update(int id, Patient patient)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return false;
            }

            existing.FullName = patient.FullName;
            existing.BirthDate = patient.BirthDate;
            existing.Phone = patient.Phone;
            _repository.Update(existing);
            return true;
        }

        public bool Delete(int id)
        {
            var patient = _repository.GetById(id);
            if (patient == null)
            {
                return false;
            }

            _repository.Delete(patient);
            return true;
        }

        public bool CanBeDeleted(int id)
        {
            return !_appointmentRepository.PatientHasAppointments(id);
        }

        // Règle métier que les Data Annotations ne peuvent pas exprimer :
        // la date de naissance ne peut pas être dans le futur.
        // Retourne un message d'erreur, ou null si tout est correct.
        public string? CheckRules(Patient patient)
        {
            if (patient.BirthDate.Date > DateTime.Today)
            {
                return "La date de naissance ne peut pas être dans le futur.";
            }
            return null;
        }

        public int Count()
        {
            return _repository.Count();
        }
    }
}
