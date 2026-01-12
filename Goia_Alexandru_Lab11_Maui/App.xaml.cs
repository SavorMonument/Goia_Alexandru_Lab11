using Microsoft.Extensions.DependencyInjection;
using Goia_Alexandru_Lab11_Maui.Data;

namespace Goia_Alexandru_Lab11_Maui
{
    public partial class App : Application
    {
        public static ShoppingListDatabase Database { get; private set; }

        public App()
        {
            Database = new ShoppingListDatabase(new RestService());
            MainPage = new NavigationPage(new ListEntryPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}