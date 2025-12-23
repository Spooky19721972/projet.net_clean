using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Bulletin
{
    public long Id { get; set; }

    public int Semestre { get; set; }

    public DateTime DateGeneration { get; set; }

    public int Statut { get; set; }

    public long EtudiantId { get; set; }

    public long AdminId { get; set; }

    public virtual Admin Admin { get; set; } = null!;

    public virtual Etudiant Etudiant { get; set; } = null!;

    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();

    public virtual StatutBulletin StatutNavigation { get; set; } = null!;
}
