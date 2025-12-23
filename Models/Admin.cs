using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Admin
{
    public long Id { get; set; }

    public float? Salary { get; set; }

    public virtual ICollection<Bulletin> Bulletins { get; set; } = new List<Bulletin>();

    public virtual ICollection<EmploiDuTemp> EmploiDuTemps { get; set; } = new List<EmploiDuTemp>();

    public virtual Utilisateur IdNavigation { get; set; } = null!;
}
