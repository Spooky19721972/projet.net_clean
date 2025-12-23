using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Seance
{
    public long Id { get; set; }

    public string JourSemaine { get; set; } = null!;

    public string HeureDebut { get; set; } = null!;

    public string HeureFin { get; set; } = null!;

    public string Salle { get; set; } = null!;

    public long EmploiDuTempsId { get; set; }

    public long ProfesseurId { get; set; }

    public virtual EmploiDuTemp EmploiDuTemps { get; set; } = null!;

    public virtual Professeur Professeur { get; set; } = null!;
}
