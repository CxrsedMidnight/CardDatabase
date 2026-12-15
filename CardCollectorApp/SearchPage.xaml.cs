namespace CardCollectorApp;

public partial class SearchPage : ContentPage
{
    private readonly SearchPageViewModel _viewModel = new();

    public SearchPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }
}