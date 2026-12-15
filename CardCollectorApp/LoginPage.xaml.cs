namespace CardCollectorApp;

public partial class LoginPage : ContentPage
{
    public const string TokenStorageKey = "jwt_token";

    private readonly LoginPageViewModel _viewModel = new();

    public LoginPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }
}