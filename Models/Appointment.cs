using System.ComponentModel.DataAnnotations;

namespace ClinicApplication.Models
{
    // Rendez-vous entre un médecin et un patient.
    // C'est une classe de jointure qui porte des données (date, motif) :
    // elle crée une relation N-N entre Doctor et Patient à partir de deux relations 1-N.
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date est obligatoire")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Le motif est obligatoire")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Le motif doit contenir entre 3 et 200 caractères")]
        public string Reason { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir un médecin")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir un patient")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
    }
}
