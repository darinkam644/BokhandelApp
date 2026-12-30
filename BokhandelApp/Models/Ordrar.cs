using System;
using System.Collections.Generic;

namespace BokhandelApp.Models;

public partial class Ordrar
{
    public int OrderId { get; set; }

    public int KundId { get; set; }

    public DateOnly Orderdatum { get; set; }

    public virtual Kunder Kund { get; set; } = null!;

    public virtual ICollection<OrderDetaljer> OrderDetaljers { get; set; } = new List<OrderDetaljer>();
}
