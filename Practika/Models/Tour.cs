using System;
using System.Collections.Generic;

namespace Practika.Models;

public partial class Tour
{
    public int TourId { get; set; }

    public int TourPrice { get; set; }

    public DateOnly TourStart { get; set; }

    public DateOnly TourFinish { get; set; }

    public int? TourHotel { get; set; }

    public string TourDescription { get; set; } = null!;

    public int? TourCityId { get; set; }

    public virtual City? TourCity { get; set; }

    public virtual Hotel? TourHotelNavigation { get; set; }

    public virtual ICollection<Client> BookingClients { get; set; } = new List<Client>();
}
