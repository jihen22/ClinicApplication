using System.ComponentModel.DataAnnotations;

namespace ClinicApplication.Models
{
    // Spécialité médicale (Cardiologie, Pédiatrie...).
    // Une spécialité regroupe plusieurs médecins : relation 1-N avec Doctor.
    public class Specialty
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères")]
        public string Name { get; set; } = "";

        // Propriété de navigation : les médecins de cette spécialité
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
