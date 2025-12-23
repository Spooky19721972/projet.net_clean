using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Professeur
{
    public long Id { get; set; }

    public string Specialite { get; set; } = null!;

    public virtual ICollection<Exercice> Exercices { get; set; } = new List<Exercice>();

    public virtual Utilisateur IdNavigation { get; set; } = null!;

    public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
}
