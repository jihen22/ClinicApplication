using ClinicApplication.Models;
using ClinicApplication.Repositories;

namespace ClinicApplication.Services
{
    // Logique métier des spécialités. L'accès aux données passe par les repositories.
    public class SpecialtyService : ISpecialtyService
    {
        private readonly IGenericRepository<Specialty> _repository;
        private readonly IDoctorRepository _doctorRepository;

        public SpecialtyService(IGenericRepository<Specialty> repository, IDoctorRepository doctorRepository)
        {
            _repository = repository;
            _doctorRepository = doctorRepository;
        }

        public List<Specialty> GetAll()
        {
            return _repository.GetAll().OrderBy(s => s.Name).ToList();
        }

        public Specialty? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Specialty specialty)
        {
            _repository.Add(specialty);
        }

        // On récupère l'entité existante puis on copie les nouvelles valeurs
        public bool Update(int id, Specialty specialty)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = specialty.Name;
            _repository.Update(existing);
            return true;
        }

        public bool Delete(int id)
        {
            var specialty = _repository.GetById(id);
            if (specialty == null)
            {
                return false;
            }

            _repository.Delete(specialty);
            return true;
        }

        // Vérifie qu'aucune autre spécialité ne porte déjà ce nom (sans tenir compte des majuscules)
        public bool NameExists(string name, int excludedId)
        {
            return _repository.GetAll()
                .Any(s => s.Id != excludedId && s.Name.Trim().ToLower() == name.Trim().ToLower());
        }

        // Règle métier : une spécialité qui a encore des médecins ne peut pas être supprimée
        public bool CanBeDeleted(int id)
        {
            return !_doctorRepository.HasDoctorsInSpecialty(id);
        }
    }
}
