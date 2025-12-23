using Project_v.Models;
using Project_v.Utilities;

namespace Project_v.Data
{
    public static class DbInitializer
    {
        public static void Initialize(SmartStudyContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Utilisateurs.Any())
            {
                return;   // DB has been seeded
            }

            var passwordHash = SecurityHelper.HashPassword("Password123!");

            var users = new Utilisateur[]
            {
                new Utilisateur { Nom = "Admin", Prenom = "System", Email = "admin@test.com", MotDePasseHash = passwordHash, Role = "Admin" },
                new Utilisateur { Nom = "Etudiant", Prenom = "Test", Email = "etudiant@test.com", MotDePasseHash = passwordHash, Role = "Etudiant" },
                new Utilisateur { Nom = "Professeur", Prenom = "Test", Email = "prof@test.com", MotDePasseHash = passwordHash, Role = "Professeur" }
            };

            foreach (var u in users)
            {
                context.Utilisateurs.Add(u);
            }
            context.SaveChanges();

            // Create Admin
            var adminUser = users[0];
            context.Admins.Add(new Admin { Id = adminUser.Id });

            // Create Etudiant
            var etudiantUser = users[1];
            context.Etudiants.Add(new Etudiant { Id = etudiantUser.Id, Apogee = "MAT123456", Niveau = "L1" });

            // Create Professeur
            var profUser = users[2];
            context.Professeurs.Add(new Professeur { Id = profUser.Id, Specialite = "Informatique" });

            context.SaveChanges();
        }
    }
}
