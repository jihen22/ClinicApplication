using ClinicApplication.Data;
using ClinicApplication.DTO;
using ClinicApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Repositories
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Liste des rendez-vous avec médecin et patient, filtrée par médecin et/ou par jour.
        // Les filtres sont ajoutés seulement s'ils sont renseignés.
        public List<Appointment> Search(int? doctorId, DateTime? date)
        {
            var query = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .AsQueryable();

            if (doctorId != null)
            {
                query = query.Where(a => a.DoctorId == doctorId);
            }

            if (date != null)
            {
                query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);
            }

            return query.OrderBy(a => a.AppointmentDate).ToList();
        }

        public Appointment? GetAppointmentWithDetails(int id)
        {
            return _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefault(a => a.Id == id);
        }

        public List<Appointment> GetAppointmentsOfDay(DateTime day)
        {
            return Search(null, day);
        }

        // Un rendez-vous dure 30 minutes : le médecin est occupé si un autre rendez-vous
        // commence moins de 30 minutes avant ou après la date demandée.
        // excludedAppointmentId sert en modification, pour ne pas comparer le rendez-vous avec lui-même.
        public bool DoctorIsBusy(int doctorId, DateTime date, int excludedAppointmentId)
        {
            DateTime start = date.AddMinutes(-30);
            DateTime end = date.AddMinutes(30);

            return _context.Appointments.Any(a =>
                a.DoctorId == doctorId
                && a.Id != excludedAppointmentId
                && a.AppointmentDate > start
                && a.AppointmentDate < end);
        }

        public bool DoctorHasAppointments(int doctorId)
        {
            return _context.Appointments.Any(a => a.DoctorId == doctorId);
        }

        public bool PatientHasAppointments(int patientId)
        {
            return _context.Appointments.Any(a => a.PatientId == patientId);
        }

        // Nombre de rendez-vous par spécialité (syntaxe de requête LINQ).
        // join ... on ... equals relie les tables, group by regroupe par spécialité,
        // et le résultat est projeté dans un DTO.
        public List<SpecialtyStatDto> CountBySpecialty()
        {
            var result = from a in _context.Appointments
                         join d in _context.Doctors on a.DoctorId equals d.Id
                         join s in _context.Specialties on d.SpecialtyId equals s.Id
                         group a by s.Name into g
                         orderby g.Count() descending
                         select new SpecialtyStatDto
                         {
                             SpecialtyName = g.Key,
                             AppointmentCount = g.Count()
                         };

            return result.ToList();
        }
    }
}
