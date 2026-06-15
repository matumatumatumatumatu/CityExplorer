using CityExplorer.Models;
using CityExplorer.Resources.Strings;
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
    public class ExploreViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private readonly PlaceDataService _data;

        public ObservableCollection<Category> Categories { get; } = new()
    {
        new Category { Emoji = PlaceDataService.History, TitleKey = "CatHistory" },
        new Category { Emoji = PlaceDataService.Parks,   TitleKey = "CatParks" },
        new Category { Emoji = PlaceDataService.Food,    TitleKey = "CatFood" },
    };

        public ObservableCollection<Place> Places { get; } = new();

        public ICommand SelectCategoryCommand { get; }
        public ICommand ShowDetailsCommand { get; }
        public ICommand AddToFavoritesCommand { get; }

        public ExploreViewModel(DatabaseService db, PlaceDataService data)
        {
            _db = db;
            _data = data;

            SelectCategoryCommand = new Command<Category>(c => LoadCategory(c.Emoji));
            ShowDetailsCommand = new Command<Place>(async p => await ShowDetails(p));
            AddToFavoritesCommand = new Command<Place>(async p => await AddToFavorites(p));

            LoadCategory(PlaceDataService.History);
        }

        private void LoadCategory(string emoji)
        {
            Places.Clear();
            foreach (var place in _data.GetByCategory(emoji))
                Places.Add(place);
        }
        private async Task ShowDetails(Place? place)
        {
            if (place is null)
                return;

            var page = CurrentPage;
            if (page is null)
                return;

            bool addRequested = await page.DisplayAlert(
                place.Name,
                place.FullDescription,
                AppResources.AddToFavorites,
                AppResources.Close);

            if (addRequested)
                await AddToFavorites(place);
        }

        private async Task AddToFavorites(Place? place)
        {
            if (place is null)
                return;

            var page = CurrentPage;
            bool saved = await _db.SaveFavoriteAsync(place);

            if (page is not null)
            {
                await page.DisplayAlert(
                    place.Name,
                    saved ? AppResources.AddedToFavorites : AppResources.AlreadyFavorite,
                    AppResources.Close);
            }
        }
        private static Page? CurrentPage =>
            Application.Current?.Windows.FirstOrDefault()?.Page;
    }
}
