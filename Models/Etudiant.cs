using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Etudiant
{
    public long Id { get; set; }

    public string Apogee { get; set; } = null!;

    public string Niveau { get; set; } = null!;

    public long? GroupeId { get; set; }

    public virtual ICollection<Bulletin> Bulletins { get; set; } = new List<Bulletin>();

    public virtual Groupe? Groupe { get; set; }

    public virtual Utilisateur IdNavigation { get; set; } = null!;

    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();

    public virtual ICollection<Soumission> Soumissions { get; set; } = new List<Soumission>();
}
