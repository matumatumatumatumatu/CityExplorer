using CityExplorer.ViewModels;

namespace CityExplorer.Views;

public partial class ExplorePage : ContentPage
{
    private IDispatcherTimer? _autoScrollTimer;

    public ExplorePage(ExploreViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        StartAutoScroll();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _autoScrollTimer?.Stop();
    }

    
    private void StartAutoScroll()
    {
        _autoScrollTimer ??= Dispatcher.CreateTimer();
        _autoScrollTimer.Interval = TimeSpan.FromSeconds(3);
        _autoScrollTimer.Tick -= OnAutoScrollTick;
        _autoScrollTimer.Tick += OnAutoScrollTick;
        _autoScrollTimer.Start();
    }

    private void OnAutoScrollTick(object? sender, EventArgs e)
    {
        int count = PlacesCarousel.ItemsSource?.Cast<object>().Count() ?? 0;
        if (count == 0)
            return;

        int next = (PlacesCarousel.Position + 1) % count;
        PlacesCarousel.Position = next;
    }
}