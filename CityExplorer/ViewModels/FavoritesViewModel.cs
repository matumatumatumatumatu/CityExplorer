using CityExplorer.Models;
using CityExplorer.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CityExplorer.ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private bool _isEmpty;

        public ObservableCollection<Place> Favorites { get; } = new();
        public bool IsEmpty
        {
            get => _isEmpty;
            private set => SetProperty(ref _isEmpty, value);
        }

        public ICommand DeleteCommand { get; }

        public FavoritesViewModel(DatabaseService db)
        {
            _db = db;
            DeleteCommand = new Command<Place>(async p => await Delete(p));
        }
        public async Task LoadAsync()
        {
            Favorites.Clear();
            var list = await _db.GetFavoritesAsync();
            foreach (var place in list)
                Favorites.Add(place);

            IsEmpty = Favorites.Count == 0;
        }

        private async Task Delete(Place? place)
        {
            if (place is null)
                return;

            await _db.DeleteFavoriteAsync(place);
            Favorites.Remove(place);
            IsEmpty = Favorites.Count == 0;
        }
    }
}
