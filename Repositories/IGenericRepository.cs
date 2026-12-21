namespace ClinicApplication.Repositories
{
    // Méthodes d'accès aux données communes à toutes les entités (CRUD).
    // T représente n'importe quelle entité : Specialty, Doctor, Patient, Appointment.
    public interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        int Count();
    }
}
