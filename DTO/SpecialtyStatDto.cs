namespace ClinicApplication.DTO
{
    // DTO : transporte le résultat de la statistique "rendez-vous par spécialité".
    // Ce n'est pas une table, seulement la forme des données à afficher.
    public class SpecialtyStatDto
    {
        public string SpecialtyName { get; set; } = "";
        public int AppointmentCount { get; set; }
    }
}
