namespace CardCollectorApp;

public partial class CollectionPage : ContentPage
{
    private readonly CollectionPageViewModel _viewModel = new();

    public CollectionPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCollectionAsync();
    }
}