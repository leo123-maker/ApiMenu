using Microsoft.Extensions.DependencyInjection;

namespace ApiMenu
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();

        }


    }
}