# Gestion Clinique : prise de rendez-vous

Application web ASP.NET Core MVC (.NET 10) de gestion des rendez-vous d'une clinique :
spécialités, médecins, patients et rendez-vous.

## Fonctionnalités

- CRUD des spécialités, médecins, patients et rendez-vous
- Recherche des patients par nom
- Filtre des rendez-vous par médecin et par jour
- Fiche patient avec l'historique de ses rendez-vous
- Tableau de bord : compteurs, rendez-vous du jour, nombre de rendez-vous par spécialité
- Règles métier :
  - pas de rendez-vous dans le passé ni en dehors de 8h00 - 18h00
  - un médecin ne peut pas avoir deux rendez-vous à moins de 30 minutes d'intervalle
  - pas de nom de spécialité en double
  - pas de suppression d'une spécialité qui a des médecins, ni d'un médecin ou d'un patient qui a des rendez-vous
  - la date de naissance ne peut pas être dans le futur

## Technologies

- ASP.NET Core MVC (.NET 10), vues Razor, Tag Helpers, Bootstrap
- Entity Framework Core 10 (Code First, migrations), SQL Server LocalDB
- LINQ (syntaxe de méthode et syntaxe de requête avec `join`, `group by`)

## Architecture

```
Controllers  ->  Services  ->  Repositories  ->  ApplicationDbContext  ->  SQL Server
  (HTTP)       (règles métier)  (accès aux données)     (EF Core)
```

- **Models** : les entités `Specialty`, `Doctor`, `Patient`, `Appointment` (Data Annotations pour la validation).
- **Data** : `ApplicationDbContext` (DbSet, API Fluent, données initiales `HasData`).
- **Repositories** : `IGenericRepository<T>` / `GenericRepository<T>` pour le CRUD commun,
  plus des repositories spécifiques (`DoctorRepository`, `PatientRepository`, `AppointmentRepository`)
  pour les requêtes avec `Include` et les requêtes LINQ.
- **Services** : une interface et une classe par entité ; elles contiennent les règles métier.
- **Controllers** : reçoivent la requête, appellent le service, renvoient la vue.
- **ViewModels / DTO** : `DashboardViewModel`, `AppointmentListViewModel`, `SpecialtyStatDto`.
- Tout est enregistré dans `Program.cs` par injection de dépendances (`AddScoped`).

Relations :

- Specialty 1 - N Doctor
- Doctor 1 - N Appointment
- Patient 1 - N Appointment
- donc Doctor N - N Patient à travers `Appointment` (classe de jointure qui porte la date et le motif)

## Installation

Prérequis : SDK .NET 10, Visual Studio (workloads « Développement web et ASP.NET » et
« Stockage et traitement des données ») ou la CLI `dotnet`, SQL Server LocalDB.

1. Installer l'outil EF Core (une seule fois) :
   ```
   dotnet tool install --global dotnet-ef
   ```
2. Créer la base `ClinicDb` à partir des migrations (les données de départ sont insérées automatiquement) :
   ```
   dotnet ef database update
   ```
   Dans Visual Studio : Console du Gestionnaire de package → `Update-Database`.
3. Lancer l'application :
   ```
   dotnet run
   ```
   ou F5 dans Visual Studio, puis ouvrir l'adresse affichée (par exemple http://localhost:5214).

La chaîne de connexion se trouve dans `appsettings.json` (`DefaultConnection`).
