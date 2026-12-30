using System;
using System.Collections.Generic;

namespace BokhandelApp.Models;

public partial class KundBestallningar
{
    public int KundId { get; set; }

    public string? Kund { get; set; }

    public int? AntalOrdrar { get; set; }
}
