using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Note
{
    public long Id { get; set; }

    public double Valeur { get; set; }

    public long EtudiantId { get; set; }

    public long BulletinId { get; set; }

    public virtual Bulletin Bulletin { get; set; } = null!;

    public virtual Etudiant Etudiant { get; set; } = null!;
}
