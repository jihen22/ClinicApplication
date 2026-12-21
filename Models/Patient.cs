using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicApplication.Models
{
    // Patient de la clinique. Un patient peut avoir plusieurs rendez-vous.
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Le téléphone doit contenir entre 8 et 15 caractères")]
        public string Phone { get; set; } = "";

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        // Âge calculé à partir de la date de naissance.
        // [NotMapped] : cette propriété n'est pas une colonne de la base.
        [NotMapped]
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - BirthDate.Year;
                // Si l'anniversaire n'est pas encore passé cette année, on retire 1
                if (BirthDate.Date > DateTime.Today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }
    }
}
