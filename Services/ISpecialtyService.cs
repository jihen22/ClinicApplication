using ClinicApplication.Models;

namespace ClinicApplication.Services
{
    // Contrat de la logique métier des spécialités. Le contrôleur dépend de cette interface.
    public interface ISpecialtyService
    {
        List<Specialty> GetAll();
        Specialty? GetById(int id);
        void Add(Specialty specialty);
        bool Update(int id, Specialty specialty);
        bool Delete(int id);
        bool NameExists(string name, int excludedId);
        bool CanBeDeleted(int id);
    }
}
