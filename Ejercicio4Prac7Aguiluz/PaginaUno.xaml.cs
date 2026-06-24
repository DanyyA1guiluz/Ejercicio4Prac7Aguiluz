using System;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio4Prac7Aguiluz;

public partial class PaginaUno : ContentPage
{
	public PaginaUno()
	{
		InitializeComponent();

	}
    // Archivo: Ejercicio4Prac7Aguiluz/PaginaUno.xaml.cs (manejar botón ya definido)
    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaginaDos());
    }


}
