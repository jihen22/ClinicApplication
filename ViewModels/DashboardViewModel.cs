using ClinicApplication.DTO;
using ClinicApplication.Models;

namespace ClinicApplication.ViewModels
{
    // Regroupe toutes les données de la page d'accueil dans un seul objet pour la vue
    public class DashboardViewModel
    {
        public int DoctorCount { get; set; }
        public int PatientCount { get; set; }
        public int AppointmentCount { get; set; }
        public List<Appointment> TodayAppointments { get; set; } = new List<Appointment>();
        public List<SpecialtyStatDto> StatsBySpecialty { get; set; } = new List<SpecialtyStatDto>();
    }
}
