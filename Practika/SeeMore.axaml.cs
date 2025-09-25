using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practika.Models;

namespace Practika;

public partial class SeeMore : Window
{
    public SeeMore(Tour tour)
    {
        InitializeComponent();
        EndTour.Text = tour.TourFinish.ToLongDateString();
        StartTour.Text = tour.TourStart.ToLongDateString();
        TourHotel.Text = tour.TourHotelNavigation.HotelName;
        TourCity.Text = tour.TourCity.CityName;
        Desc.Text = tour.TourDescription;
    }
}