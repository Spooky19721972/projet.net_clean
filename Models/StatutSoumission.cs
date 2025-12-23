using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class StatutSoumission
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public virtual ICollection<Soumission> Soumissions { get; set; } = new List<Soumission>();
}
