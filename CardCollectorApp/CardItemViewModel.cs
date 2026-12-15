namespace CardCollectorApp;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class CardItemViewModel : INotifyPropertyChanged
{
    private bool _showingBack;
    private bool _isAdding;
    private string _addButtonText = "+ Add";
    private int _quantity = 1;
    public bool ShowQuantityControls { get; }
    public bool ShowAddButton { get; }

    public CardItemViewModel(
        Card card,
        int quantity = 1,
        int collectionItemId = 0,
        bool showQuantityControls = true,
        bool showAddButton = true)
    {
        Card = card;
        _quantity = quantity;
        CollectionItemId = collectionItemId;
        ShowQuantityControls = showQuantityControls;
        ShowAddButton = showAddButton;
    }

    public Card Card { get; }

    public int CollectionItemId { get; set; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity != value)
            {
                _quantity = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasBackSide => !string.IsNullOrWhiteSpace(Card.BackNormalImageURL);

    public string? CurrentImage =>
        _showingBack && HasBackSide
            ? Card.BackNormalImageURL
            : Card.FrontNormalImageURL ?? Card.BackNormalImageURL;

    public string FlipButtonText => _showingBack ? "Show Front" : "Flip Card";

    public string AddButtonText
    {
        get => _addButtonText;
        set
        {
            if (_addButtonText != value)
            {
                _addButtonText = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsAdding
    {
        get => _isAdding;
        set
        {
            if (_isAdding != value)
            {
                _isAdding = value;
                OnPropertyChanged();
            }
        }
    }

    public void ToggleSide()
    {
        if (!HasBackSide)
        {
            return;
        }

        _showingBack = !_showingBack;
        OnPropertyChanged(nameof(CurrentImage));
        OnPropertyChanged(nameof(FlipButtonText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        void Raise() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        if (MainThread.IsMainThread)
            Raise();
        else
            MainThread.BeginInvokeOnMainThread(Raise);
    }
}