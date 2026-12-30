using System;
using System.Collections.Generic;

namespace BokhandelApp.Models;

public partial class OrderDetaljer
{
    public int OrderId { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int Antal { get; set; }

    public decimal Forsaljningspris { get; set; }

    public virtual Bocker Isbn13Navigation { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
