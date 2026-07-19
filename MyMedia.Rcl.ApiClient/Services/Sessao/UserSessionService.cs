namespace MyMedia.Rcl.ApiClient.Services.Sessao;
public sealed class UserSessionService : IUserSessionService
{
    private const string TokenKey = "MyMediaToken";

    private readonly ILocalStorageService _localStorage;

    private TokenDTO? _cachedToken;
    private bool _hasCache;
    private bool _loadedFromStorage;

    public event Action? AuthStateChanged;

    public UserSessionService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task Login(TokenDTO token)
    {
        _cachedToken = token;
        _hasCache = true;

        try
        {
            var json = JsonSerializer.Serialize(token);
            await _localStorage.SetItemAsStringAsync(TokenKey, json);
        }
        catch
        {}

        RaiseChanged();
    }

    public async Task<TokenDTO?> GetToken()
    {
        if (_hasCache)
            return _cachedToken;

        await TryLoadFromStorageAsync();
        return _cachedToken;
    }

    public async Task<bool> IsUserLoggedIn()
    {
        var token = await GetToken();
        return token != null && !string.IsNullOrWhiteSpace(token.AccessToken);
    }

    public async Task<bool> IsFornecedorAsync()
    {
        var token = await GetToken();
        return token?.UtilizadorTipo?.Equals("Fornecedor", StringComparison.OrdinalIgnoreCase) == true;
    }

    public async Task Logout()
    {
        _cachedToken = null;
        _hasCache = true;
        _loadedFromStorage = true;

        try
        {
            await _localStorage.RemoveItemAsync(TokenKey);
        }
        catch
        {}

        RaiseChanged();
    }

    private async Task TryLoadFromStorageAsync()
    {
        if (_loadedFromStorage)
        {
            _hasCache = true;
            return;
        }

        try
        {
            var json = await _localStorage.GetItemAsStringAsync(TokenKey);
            _cachedToken = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<TokenDTO>(json);

            _loadedFromStorage = true;
            _hasCache = true;
        }
        catch
        {
            _loadedFromStorage = false;
            _hasCache = false;
            _cachedToken = null;
        }
    }

    private void RaiseChanged()
    {
        try
        {
            AuthStateChanged?.Invoke();
        }
        catch
        {}
    }
}
