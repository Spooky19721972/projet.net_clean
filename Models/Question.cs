using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Question
{
    public long Id { get; set; }

    public string Enonce { get; set; } = null!;

    public string Type { get; set; } = null!;

    public double Points { get; set; }

    public long? QcmId { get; set; }

    public virtual QCM? Qcm { get; set; }

    // Existing ExerciceId link might be replaced by QcmId if Question belongs to QCM specifically
    // But diagram shows Question connected to QCM.
    // I will comment out ExerciceId if it is specific to QCM
    // public long ExerciceId { get; set; }

    // public virtual Exercice Exercice { get; set; } = null!;

    public virtual ICollection<Choix> Choix { get; set; } = new List<Choix>();
}
