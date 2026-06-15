namespace CityExplorer.Views;

public partial class MainTabbedPage : TabbedPage
{
    // Lehed süstitakse DI kaudu (igal on oma ViewModel ja lokaliseeritud Title).
    public MainTabbedPage(ExplorePage explore, FavoritesPage favorites, SettingsPage settings)
    {
        InitializeComponent();

        Children.Add(explore);
        Children.Add(favorites);
        Children.Add(settings);
    }
}