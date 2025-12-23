using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class EmploiDuTemp
{
    public long Id { get; set; }

    public int Semestre { get; set; }

    public long AdminId { get; set; }

    public long GroupeId { get; set; }

    public virtual Admin Admin { get; set; } = null!;

    public virtual Groupe Groupe { get; set; } = null!;

    public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
}
