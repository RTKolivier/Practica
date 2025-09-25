using System;
using Avalonia.Controls;
using System.Collections.Generic;
using Practika.Models;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Practika
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TourList.ItemsSource = Tours;
            Filter.ItemsSource = City;

        }
        private List<string> City = DbHelper.context.Cities.Select(x=>x.CityName).ToList();
        private void CreateClient_OnClick(object? sender, RoutedEventArgs e)
        {
           ClientReg clientReg = new ClientReg();
            clientReg.Show();
            Close();
        }

        public List<Tour> Tours = DbHelper.context.Tours
            .Include(x => x.TourCity)
            .Include(x=> x.TourHotelNavigation)
            .ToList();
            
        private void SeeMore_OnClick(object? sender, RoutedEventArgs e)
        {
            int tourid = (int)(sender as Button).Tag;
            var selectedtour = Tours.FirstOrDefault(x => x.TourId == tourid);
            SeeMore seeMore = new SeeMore(selectedtour);
            seeMore.Show();
        }

        private void StartTourDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            var selectedDate = SelectedDate.SelectedDate;
            var tourlist = Tours;
            if (selectedDate != null)
            {
                TourList.ItemsSource = tourlist.Where(x=> x.TourStart >= DateOnly.FromDateTime((DateTime)selectedDate)).ToList();
            }
        }

        private void CityChaged(object? sender, SelectionChangedEventArgs e)
        {
            var selectedCity = Filter.SelectionBoxItem as string;
            var tourlist = Tours;
            if (selectedCity != null)
            {
                TourList.ItemsSource = Tours.FindAll(x => x.TourCity.CityName == selectedCity);
            }
        }
    }

}