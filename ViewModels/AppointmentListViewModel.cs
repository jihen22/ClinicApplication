using ClinicApplication.Models;

namespace ClinicApplication.ViewModels
{
    // Données de la page liste des rendez-vous : le résultat + les filtres choisis
    public class AppointmentListViewModel
    {
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public int? DoctorId { get; set; }
        public DateTime? Date { get; set; }
    }
}
