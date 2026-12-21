using ClinicApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Data
{
    // ApplicationDbContext représente la base de données ClinicDb.
    // Chaque DbSet correspond à une table.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // Configuration avec l'API Fluent + données initiales (seed)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Deux spécialités ne peuvent pas avoir le même nom
            modelBuilder.Entity<Specialty>()
                .HasIndex(s => s.Name)
                .IsUnique();

            // Un Doctor a une Specialty, une Specialty a plusieurs Doctors.
            // Restrict : on ne peut pas supprimer une spécialité qui a encore des médecins.
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Specialty)
                .WithMany(s => s.Doctors)
                .HasForeignKey(d => d.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restrict : on garde l'historique des rendez-vous,
            // donc pas de suppression en cascade d'un médecin ou d'un patient.
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data avec HasData : les clés primaires et étrangères doivent être données explicitement
            modelBuilder.Entity<Specialty>().HasData(
                new Specialty { Id = 1, Name = "Médecine générale" },
                new Specialty { Id = 2, Name = "Cardiologie" },
                new Specialty { Id = 3, Name = "Pédiatrie" },
                new Specialty { Id = 4, Name = "Dermatologie" });

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, FullName = "Dr. Sami Ben Ali", Phone = "71234567", SpecialtyId = 1 },
                new Doctor { Id = 2, FullName = "Dr. Leila Trabelsi", Phone = "71345678", SpecialtyId = 2 },
                new Doctor { Id = 3, FullName = "Dr. Karim Gharbi", Phone = "71456789", SpecialtyId = 3 },
                new Doctor { Id = 4, FullName = "Dr. Amira Jlassi", Phone = "71567890", SpecialtyId = 4 });

            modelBuilder.Entity<Patient>().HasData(
                new Patient { Id = 1, FullName = "Mohamed Hamdi", BirthDate = new DateTime(1985, 4, 12), Phone = "22111222" },
                new Patient { Id = 2, FullName = "Sarra Mansouri", BirthDate = new DateTime(1997, 9, 3), Phone = "55333444" },
                new Patient { Id = 3, FullName = "Youssef Kefi", BirthDate = new DateTime(2018, 1, 25), Phone = "98555666" });

            modelBuilder.Entity<Appointment>().HasData(
                new Appointment { Id = 1, AppointmentDate = new DateTime(2027, 1, 11, 9, 0, 0), Reason = "Consultation de contrôle", DoctorId = 1, PatientId = 1 },
                new Appointment { Id = 2, AppointmentDate = new DateTime(2027, 1, 11, 10, 30, 0), Reason = "Douleurs thoraciques", DoctorId = 2, PatientId = 1 },
                new Appointment { Id = 3, AppointmentDate = new DateTime(2027, 1, 12, 14, 0, 0), Reason = "Vaccination", DoctorId = 3, PatientId = 3 },
                new Appointment { Id = 4, AppointmentDate = new DateTime(2027, 1, 13, 11, 0, 0), Reason = "Allergie cutanée", DoctorId = 4, PatientId = 2 });
        }
    }
}
