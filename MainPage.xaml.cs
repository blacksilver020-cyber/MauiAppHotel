using System;

namespace MauiAppHotel;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnReservarClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Reserva", "Reserva realizada com sucesso!", "OK");
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}