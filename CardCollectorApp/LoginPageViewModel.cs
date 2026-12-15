namespace CardCollectorApp;

using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;

public class LoginPageViewModel : INotifyPropertyChanged
{
    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5196/")
    };

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;
    private bool _isBusy;

    public LoginPageViewModel()
    {
        LoginCommand = new Command(async () => await AuthenticateAsync("api/auth/login", isRegister: false), () => !IsBusy);
        RegisterCommand = new Command(async () => await AuthenticateAsync("api/auth/register", isRegister: true), () => !IsBusy);
    }

    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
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

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(AreButtonsEnabled));
                ((Command)LoginCommand).ChangeCanExecute();
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public bool AreButtonsEnabled => !IsBusy;

    private async Task AuthenticateAsync(string endpoint, bool isRegister)
    {
        ClearError();

        string username = Username.Trim();
        string password = Password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            SetError("Please enter both username and password.");
            return;
        }

        IsBusy = true;

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync(endpoint, new AuthRequest(username, password));

            if (!response.IsSuccessStatusCode)
            {
                SetError(await ReadErrorMessageAsync(response, isRegister));
                return;
            }

            AuthResponse? auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth is null || string.IsNullOrWhiteSpace(auth.UserId) || string.IsNullOrWhiteSpace(auth.Token))
            {
                SetError("Could not read user session or token from server.");
                return;
            }

            await SecureStorage.Default.SetAsync(LoginPage.TokenStorageKey, auth.Token);

            UserSession.UserId = auth.UserId;
            UserSession.Username = auth.Username;

            if (Application.Current?.Windows.FirstOrDefault() is Window window)
            {
                window.Page = new AppShell();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AUTH ERROR ({endpoint}): {ex}");
            SetError(isRegister ? "Could not register." : "Could not log in.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, bool isRegister)
    {
        if (!isRegister && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "Invalid username or password.";
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("errors", out JsonElement errorsElement) && errorsElement.ValueKind == JsonValueKind.Array)
            {
                string joined = string.Join(" ", errorsElement.EnumerateArray()
                    .Select(item => item.GetString())
                    .Where(text => !string.IsNullOrWhiteSpace(text)));

                if (!string.IsNullOrWhiteSpace(joined))
                {
                    return joined;
                }
            }

            if (root.TryGetProperty("message", out JsonElement messageElement) && messageElement.ValueKind == JsonValueKind.String)
            {
                string? message = messageElement.GetString();
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return message;
                }
            }
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Debug.WriteLine($"AUTH ERROR JSON PARSE: {ex.Message}");
        }

        return isRegister ? "Could not register." : "Could not log in.";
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

    private sealed record AuthRequest(string Username, string Password);
    private sealed record AuthResponse(string UserId, string Username, string Token);
}