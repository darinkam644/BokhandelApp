using System;
using System.Collections.Generic;

namespace BokhandelApp.Models;

public partial class Bocker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Sprak { get; set; } = null!;

    public decimal Pris { get; set; }

    public DateOnly? Utgivningsdatum { get; set; }

    public string? Genre { get; set; }

    public int? ForlagId { get; set; }

    public virtual Forlag? Forlag { get; set; }

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<OrderDetaljer> OrderDetaljers { get; set; } = new List<OrderDetaljer>();

    public virtual ICollection<Forfattare> Forfattares { get; set; } = new List<Forfattare>();
}
