using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Utilisateur
{
    public long Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasseHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual Admin? Admin { get; set; }

    public virtual Etudiant? Etudiant { get; set; }

    public virtual Professeur? Professeur { get; set; }
}
