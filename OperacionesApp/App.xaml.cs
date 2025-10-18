using Microsoft.Maui.Controls;

namespace OperacionesApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

           
            MainPage = new NavigationPage(new MainPage())
            {
                BarBackgroundColor = Color.FromArgb("#4B0082"), 
                BarTextColor = Colors.White                     
            };
        }
    }
}
