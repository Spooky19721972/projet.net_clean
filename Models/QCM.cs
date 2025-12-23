using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class QCM : Exercice
{
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    // Diagram shows calculatriceScore() method, but we usually implement logic elsewhere
}
