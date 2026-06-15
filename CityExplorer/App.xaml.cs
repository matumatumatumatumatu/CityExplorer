using CityExplorer.Services;
using CityExplorer.Views;
using System.Globalization;

namespace CityExplorer
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;

        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;

            
            LocalizationResourceManager.Instance.SetCulture(new CultureInfo("et"));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var tabbedPage = _services.GetRequiredService<MainTabbedPage>();
            return new Window(tabbedPage);
        }
    }
}