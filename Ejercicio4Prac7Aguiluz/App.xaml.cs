using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio4Prac7Aguiluz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new PaginaUno());
        }

       
    }
}