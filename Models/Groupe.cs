using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Groupe
{
    public long Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Annee { get; set; } = null!;

    public virtual ICollection<EmploiDuTemp> EmploiDuTemps { get; set; } = new List<EmploiDuTemp>();

    public virtual ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();

    public virtual ICollection<Exercice> Exercices { get; set; } = new List<Exercice>();
}
