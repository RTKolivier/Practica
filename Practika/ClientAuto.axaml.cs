using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Practika;

public partial class ClientAuto : Window
{
    public ClientAuto()
    {
        InitializeComponent();
    }
    private void Auto_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ClientFio_TextBox.Text == "123" && ClientPhone_TextBox.Text == "123")
        {
            AddTour addTour = new AddTour();
            addTour.Show();
            Close();
        }
        else
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}