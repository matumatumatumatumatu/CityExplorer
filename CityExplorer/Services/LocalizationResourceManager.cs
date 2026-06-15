using CityExplorer.Resources.Strings;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityExplorer.Services
{
    public class LocalizationResourceManager : INotifyPropertyChanged
    {
        public static LocalizationResourceManager Instance { get; } = new();

        private LocalizationResourceManager()
        {
            
            AppResources.Culture = CultureInfo.CurrentUICulture;
        }

        
        public string this[string key] =>
            AppResources.ResourceManager.GetString(key, AppResources.Culture) ?? $"[{key}]";

        public void SetCulture(CultureInfo culture)
        {
            AppResources.Culture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;


            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
