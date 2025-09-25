using System;
using System.Collections.Generic;

namespace Practika.Models;

public partial class Client
{
    public int ClientsId { get; set; }

    public string ClientsFio { get; set; } = null!;

    public string ClientsPhone { get; set; } = null!;

    public virtual ICollection<Tour> BookingTours { get; set; } = new List<Tour>();
}
