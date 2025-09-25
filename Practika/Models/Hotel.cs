using System;
using System.Collections.Generic;

namespace Practika.Models;

public partial class Hotel
{
    public int HotelId { get; set; }

    public string HotelName { get; set; } = null!;

    public int HotelStars { get; set; }

    public virtual ICollection<Tour> Tours { get; set; } = new List<Tour>();

    public virtual ICollection<Convenience> HotelFacilitiesConveniences { get; set; } = new List<Convenience>();
}
