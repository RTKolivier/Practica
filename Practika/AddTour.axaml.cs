using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Practika.Models;

namespace Practika;

public partial class AddTour : Window
{
    private List<string> City = DbHelper.context.Cities.Select(x=>x.CityName).ToList();
    
    private List<string> Hotel = DbHelper.context.Hotels.Select(x=>x.HotelName).ToList();
    public AddTour()
    {
        InitializeComponent();
        NameCity_TextBox.ItemsSource = City;
        NameHotel_TextBox.ItemsSource = Hotel;
    }

    public Tour lastTour = DbHelper.context.Tours.OrderBy(x => x.TourId).Last();
    

    private void SaveTour_OnClick(object? sender, RoutedEventArgs e)
    {
        City selectCity = DbHelper.context.Cities.FirstOrDefault(x => x.CityName == NameCity_TextBox.SelectionBoxItem);
        Hotel selectHotel = DbHelper.context.Hotels.FirstOrDefault(x => x.HotelName == NameHotel_TextBox.SelectionBoxItem);
        var newTour = new Tour
        {
TourId = lastTour.TourId + 1,
TourCityId = selectCity.CityId,
TourHotel = selectHotel.HotelId,
TourStart = DateOnly.Parse(StartTour_TextBox.Text),
TourFinish = DateOnly.Parse(FinishTour_TextBox.Text),
TourDescription = Desc_TextBox.Text
        };
        DbHelper.context.Tours.Add(newTour);
        DbHelper.context.SaveChanges();
        MainWindow main = new MainWindow();
        main.Show();
        Close();
    }
}