using System;
using System.Collections.Generic;

namespace Practika.Models;

public partial class Convenience
{
    public int ConvenienceId { get; set; }

    public string ConvenienceType { get; set; } = null!;

    public virtual ICollection<Hotel> HotelFacilitiesHotels { get; set; } = new List<Hotel>();
}
