using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Practika.Models;

namespace Practika;

public partial class ClientReg : Window
{
    public ClientReg()
    {
        InitializeComponent();
    }
    public Client lastClient  = DbHelper.context.Clients.OrderBy(x => x.ClientsId).Last();
    private void Reg_OnClick(object? sender, RoutedEventArgs e)
    {
        var findClient = DbHelper.context.Clients.FirstOrDefault(x =>
            x.ClientsFio == ClientFio_TextBox.Text && x.ClientsPhone == ClientPhone_TextBox.Text);
        if (findClient != null)
        {
            var newClients = new Client
            {
                ClientsId = lastClient.ClientsId + 1,
                ClientsFio = ClientFio_TextBox.Text,
                ClientsPhone = ClientPhone_TextBox.Text
            };
            DbHelper.context.Clients.Add(newClients);
            DbHelper.context.SaveChanges();
            Close();
        }
        else Error_TextBlock.Text = "Ошибка ввода";
    }

    private void Auto_OnClick(object? sender, RoutedEventArgs e)
    {
        ClientAuto clientAuto = new ClientAuto();
        clientAuto.Show();
        Close();
    }
}