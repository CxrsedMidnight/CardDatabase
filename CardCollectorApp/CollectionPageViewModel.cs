namespace CardCollectorApp;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

public class CollectionPageViewModel : INotifyPropertyChanged
{
    private readonly CardApiService _cardApiService = new();
    private List<CollectionItem> _collectionItems = new();
    private bool _isAddingCards;
    private int _searchVersion;

    private string _cardCountText = "Cards in collection: 0";
    private string _modeButtonText = "Add Cards";
    private string _searchPlaceholder = "Search in your collection...";
    private string _searchText = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;

    public CollectionPageViewModel()
    {
        LoadCollectionCommand = new Command(async () => await LoadCollectionAsync());
        ToggleModeCommand = new Command(async () => await ToggleModeAsync());
        FlipCardCommand = new Command<CardItemViewModel>(item => item?.ToggleSide());
        AddCardCommand = new Command<CardItemViewModel>(async item => await AddCardAsync(item));
        IncrementQuantityCommand = new Command<CardItemViewModel>(async item => await IncrementQuantityAsync(item));
        DecrementQuantityCommand = new Command<CardItemViewModel>(async item => await DecrementQuantityAsync(item));
        LogoutCommand = new Command(Logout);
    }

    public ObservableCollection<CardItemViewModel> DisplayedItems { get; } = new();

    public ICommand LoadCollectionCommand { get; }
    public ICommand ToggleModeCommand { get; }
    public ICommand FlipCardCommand { get; }
    public ICommand AddCardCommand { get; }
    public ICommand IncrementQuantityCommand { get; }
    public ICommand DecrementQuantityCommand { get; }
    public ICommand LogoutCommand { get; }

    public string CardCountText
    {
        get => _cardCountText;
        private set => SetProperty(ref _cardCountText, value);
    }

    public string ModeButtonText
    {
        get => _modeButtonText;
        private set => SetProperty(ref _modeButtonText, value);
    }

    public string SearchPlaceholder
    {
        get => _searchPlaceholder;
        private set => SetProperty(ref _searchPlaceholder, value);
    }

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

    public async Task LoadCollectionAsync()
    {
        try
        {
            ClearError();
            _collectionItems = await _cardApiService.GetCollectionAsync();
            UpdateCardCount();

            if (!_isAddingCards)
            {
                ShowFilteredCollection(SearchText);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"COLLECTION ERROR: {ex}");
            SetError("Could not load your collection.");
        }
    }

    private async Task ToggleModeAsync()
    {
        _isAddingCards = !_isAddingCards;
        ++_searchVersion;
        SearchText = string.Empty;
        ClearError();

        if (_isAddingCards)
        {
            ModeButtonText = "My Collection";
            SearchPlaceholder = "Search all cards to add...";
            ReplaceDisplayedItems(Enumerable.Empty<CardItemViewModel>());
        }
        else
        {
            ModeButtonText = "Add Cards";
            SearchPlaceholder = "Search in your collection...";
            await LoadCollectionAsync();
        }
    }

    private async Task HandleSearchTextChangedAsync(string? newText)
    {
        int currentSearch = ++_searchVersion;
        string query = newText?.Trim() ?? string.Empty;

        if (!_isAddingCards)
        {
            ShowFilteredCollection(query);
            return;
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            ReplaceDisplayedItems(Enumerable.Empty<CardItemViewModel>());
            return;
        }

        await Task.Delay(400);
        if (currentSearch != _searchVersion || !_isAddingCards)
            return;

        if (query != SearchText.Trim())
            return;

        try
        {
            ClearError();
            List<Card> cards = await _cardApiService.SearchCardsAsync(query);
            if (currentSearch != _searchVersion || !_isAddingCards)
                return;

            var items = cards.Select(card =>
                new CardItemViewModel(card, showQuantityControls: false, showAddButton: true));

            ReplaceDisplayedItems(items);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SEARCH ERROR: {ex}");
            SetError("Could not search cards.");
        }
    }

    private void ShowFilteredCollection(string? text)
    {
        string query = text?.Trim() ?? string.Empty;
        var items = new List<CardItemViewModel>();

        foreach (CollectionItem dbItem in _collectionItems)
        {
            if (dbItem.Card == null)
                continue;

            bool matchesName = dbItem.Card.Name != null &&
                               dbItem.Card.Name.Contains(query, StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(query) || matchesName)
            {
                items.Add(new CardItemViewModel(
                    dbItem.Card,
                    dbItem.Quantity,
                    dbItem.ID,
                    showQuantityControls: true,
                    showAddButton: false));
            }
        }

        ReplaceDisplayedItems(items);
    }

    private async Task AddCardAsync(CardItemViewModel? item)
    {
        if (item is null || item.IsAdding)
            return;

        try
        {
            ClearError();
            item.IsAdding = true;
            item.AddButtonText = "Adding...";

            CollectionItem savedItem = await _cardApiService.AddToCollectionAsync(item.Card.Id);

            CollectionItem? existing = _collectionItems.FirstOrDefault(i => i.ID == savedItem.ID);
            if (existing != null)
            {
                existing.Quantity = savedItem.Quantity;
            }
            else
            {
                savedItem.Card = item.Card;
                _collectionItems.Add(savedItem);
            }

            UpdateCardCount();

            item.AddButtonText = "Added!";
            await Task.Delay(800);
            item.AddButtonText = "+ Add";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ADD ERROR: {ex}");
            item.AddButtonText = "Error";
            await Task.Delay(1000);
            item.AddButtonText = "+ Add";
        }
        finally
        {
            item.IsAdding = false;
        }
    }

    private async Task IncrementQuantityAsync(CardItemViewModel? vm)
    {
        if (vm is null || vm.CollectionItemId == 0)
            return;

        try
        {
            ClearError();
            int newQty = await _cardApiService.IncrementQuantityAsync(vm.CollectionItemId);
            vm.Quantity = newQty;

            CollectionItem? dbItem = _collectionItems.FirstOrDefault(i => i.ID == vm.CollectionItemId);
            if (dbItem != null)
            {
                dbItem.Quantity = newQty;
            }

            UpdateCardCount();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"INCREMENT ERROR: {ex}");
            SetError("Could not update card quantity.");
        }
    }

    private async Task DecrementQuantityAsync(CardItemViewModel? vm)
    {
        if (vm is null || vm.CollectionItemId == 0)
            return;

        try
        {
            ClearError();
            int newQty = await _cardApiService.DecrementQuantityAsync(vm.CollectionItemId);

            if (newQty <= 0)
            {
                _collectionItems.RemoveAll(i => i.ID == vm.CollectionItemId);
                DisplayedItems.Remove(vm);
            }
            else
            {
                vm.Quantity = newQty;

                CollectionItem? dbItem = _collectionItems.FirstOrDefault(i => i.ID == vm.CollectionItemId);
                if (dbItem != null)
                {
                    dbItem.Quantity = newQty;
                }
            }

            UpdateCardCount();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DECREMENT ERROR: {ex}");
            SetError("Could not update card quantity.");
        }
    }

    private void Logout()
    {
        UserSession.Clear();

        if (Application.Current?.Windows.FirstOrDefault() is Window window)
        {
            window.Page = new LoginPage();
        }
    }

    private void UpdateCardCount()
    {
        int total = _collectionItems.Sum(item => item.Quantity);
        CardCountText = $"Cards in collection: {total}";
    }

    private void ReplaceDisplayedItems(IEnumerable<CardItemViewModel> items)
    {
        DisplayedItems.Clear();
        foreach (var item in items)
        {
            DisplayedItems.Add(item);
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