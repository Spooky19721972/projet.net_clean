using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class StatutBulletin
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public virtual ICollection<Bulletin> Bulletins { get; set; } = new List<Bulletin>();
}
