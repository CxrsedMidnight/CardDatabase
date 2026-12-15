namespace CardCollectorApp;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;

public class SearchPageViewModel : INotifyPropertyChanged
{
    private readonly CardApiService _cardApiService = new();
    private int _searchVersion;
    private string _searchText = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;

    public SearchPageViewModel()
    {
        FlipCardCommand = new Command<CardItemViewModel>(item => item?.ToggleSide());
    }

    public ObservableCollection<CardItemViewModel> CardItems { get; } = new();

    public ICommand FlipCardCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _ = HandleSearchTextChangedAsync(value);
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public bool HasError
    {
        get => _hasError;
        private set => SetProperty(ref _hasError, value);
    }

    private async Task HandleSearchTextChangedAsync(string? newText)
    {
        int currentSearch = ++_searchVersion;
        string query = newText?.Trim() ?? string.Empty;

        if (query.Length < 2)
        {
            CardItems.Clear();
            ClearError();
            return;
        }

        await Task.Delay(500);
        if (currentSearch != _searchVersion)
            return;

        if (string.IsNullOrWhiteSpace(query) || query != SearchText.Trim())
            return;

        try
        {
            ClearError();

            List<Card> cards = await _cardApiService.SearchCardsAsync(query);
            if (currentSearch != _searchVersion)
                return;

            CardItems.Clear();
            foreach (Card card in cards)
            {
                CardItems.Add(new CardItemViewModel(card));
            }
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"HTTP ERROR: {ex}");
            if (currentSearch == _searchVersion)
            {
                SetError("Could not retrieve cards.");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SEARCH ERROR: {ex}");
            if (currentSearch == _searchVersion)
            {
                SetError("Could not retrieve cards.");
            }
        }
    }

    private void SetError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }

    private void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        void Raise() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        if (MainThread.IsMainThread)
            Raise();
        else
            MainThread.BeginInvokeOnMainThread(Raise);
    }
}