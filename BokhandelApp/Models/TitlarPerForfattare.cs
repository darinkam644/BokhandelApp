using System;
using System.Collections.Generic;

namespace BokhandelApp.Models;

public partial class TitlarPerForfattare
{
    public int ForfattarId { get; set; }

    public string Namn { get; set; } = null!;

    public int? Alder { get; set; }

    public int? Titlar { get; set; }

    public decimal Lagervarde { get; set; }
}
