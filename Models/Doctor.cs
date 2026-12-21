using System.ComponentModel.DataAnnotations;

namespace ClinicApplication.Models
{
    // Médecin de la clinique. Il appartient à une seule spécialité
    // et peut avoir plusieurs rendez-vous.
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Le téléphone doit contenir entre 8 et 15 caractères")]
        public string Phone { get; set; } = "";

        // Clé étrangère vers Specialty (relation 1-N)
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir une spécialité")]
        public int SpecialtyId { get; set; }

        // Propriété de navigation inverse (nullable pour ne pas bloquer la validation du formulaire)
        public Specialty? Specialty { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
