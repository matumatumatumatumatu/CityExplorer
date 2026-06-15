using CityExplorer.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CityExplorer.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        public ICommand SetLanguageCommand { get; }
        public ICommand SetThemeCommand { get; }

        public SettingsViewModel()
        {
            SetLanguageCommand = new Command<string>(SetLanguage);
        }
        private void SetLanguage(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture))
                return;

            LocalizationResourceManager.Instance.SetCulture(new CultureInfo(culture));
        }
    }
}
