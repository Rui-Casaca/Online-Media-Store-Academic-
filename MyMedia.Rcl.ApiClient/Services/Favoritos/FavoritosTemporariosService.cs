namespace MyMedia.Rcl.ApiClient.Services.Favoritos;

public class FavoritosTemporariosService : IFavoritosTemporariosServices
{
    private HashSet<ProdutoFavorito> _produtosFavoritos = new();
    private readonly ILocalStorageService _localStorageService;

    public event Action? OnChange;

    private bool _suppressNotify;
    private void Notify()
    {
        if (!_suppressNotify)
            OnChange?.Invoke();
    }

    private async Task RunBatch(Func<Task> action)
    {
        _suppressNotify = true;
        try { await action(); }
        finally
        {
            _suppressNotify = false;
            Notify();
        }
    }

    public FavoritosTemporariosService(ILocalStorageService localStorageService)
    {
        _localStorageService = localStorageService;
    }

    private async Task<HashSet<ProdutoFavorito>> GetLocalProdutosFavoritos()
    {
        string? result = null;

        try { result = await _localStorageService.GetItemAsStringAsync("favoritos").AsTask(); }
        catch { /* ignora */ }

        if (string.IsNullOrEmpty(result))
            return new HashSet<ProdutoFavorito>();

        return JsonSerializer.Deserialize<HashSet<ProdutoFavorito>>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new HashSet<ProdutoFavorito>();
    }

    private Task GuardarFavoritos(HashSet<ProdutoFavorito> favoritos) =>
        _localStorageService.SetItemAsync("favoritos", favoritos).AsTask();

    public async Task<IEnumerable<ProdutoFavorito>> GetProdutosFavoritos()
    {
        _produtosFavoritos = await GetLocalProdutosFavoritos();
        return _produtosFavoritos;
    }

    public int getNumeroProdutosFavoritos() => _produtosFavoritos.Count;

    public async Task AdicionarProdutoFavorito(ProdutoFavorito produtoFavorito)
    {
        if (_produtosFavoritos.Count == 0)
            _produtosFavoritos = await GetLocalProdutosFavoritos();

        var added = _produtosFavoritos.Add(produtoFavorito);
        if (!added) return;

        await GuardarFavoritos(_produtosFavoritos);
        Notify();
    }


    public async Task RemoveProdutoFavorito(ProdutoFavorito produtoFavorito)
    {
        if (_produtosFavoritos.Count == 0)
            _produtosFavoritos = await GetLocalProdutosFavoritos();

        _produtosFavoritos.Remove(produtoFavorito);
        await GuardarFavoritos(_produtosFavoritos);
        Notify();
    }

    public async Task RemoveProdutoFavoritoPorId(int id)
    {
        if (_produtosFavoritos.Count == 0)
            _produtosFavoritos = await GetLocalProdutosFavoritos();

        var produtoFavorito = _produtosFavoritos.FirstOrDefault(p => p.ProdutoId == id);
        if (produtoFavorito != null)
        {
            _produtosFavoritos.Remove(produtoFavorito);
            await GuardarFavoritos(_produtosFavoritos);
            Notify();
        }
    }

    public async Task LimparProdutosFavoritos()
    {
        _produtosFavoritos.Clear();
        await _localStorageService.RemoveItemAsync("favoritos").AsTask();
        Notify();
    }

    public async Task SincronizarFavoritosComAPI(IApiService apiServices, bool isUserLoggedIn)
    {
        if (!isUserLoggedIn) return;

        await RunBatch(async () =>
        {
            var favoritosLocais = (await GetProdutosFavoritos()).ToList();

            var respostaApi = await apiServices.GetFavoritos();

            if (!respostaApi.Success)
                return;

            var favoritosApi = respostaApi.Data ?? new List<ProdutoFavorito>();

            foreach (var favoritoLocal in favoritosLocais)
                if (!favoritosApi.Any(f => f.ProdutoId == favoritoLocal.ProdutoId))
                    await apiServices.AdicionarFavorito(favoritoLocal.ProdutoId);

            var favoritosAtualizados = await apiServices.GetFavoritos();

            if (!favoritosAtualizados.Success)
                return;

            _produtosFavoritos.Clear();

            if (favoritosAtualizados.Data != null)
                foreach (var f in favoritosAtualizados.Data)
                    _produtosFavoritos.Add(f);

            await GuardarFavoritos(_produtosFavoritos);
        });
    }

    public async Task<bool> AdicionarFavoritoServico(int produtoId, IApiService apiServices, IUserSessionService userSessionService)
    {

        await AdicionarProdutoFavorito(new ProdutoFavorito { ProdutoId = produtoId });

        if (!await userSessionService.IsUserLoggedIn())
            return true;

        try
        {
            var favoritosApi = await apiServices.GetFavoritos();

            if (!favoritosApi.Success)
                return false;

            var jaExiste = favoritosApi.Data != null && favoritosApi.Data.Any(f => f.ProdutoId == produtoId);
            if (jaExiste)
                return true;

            var resp = await apiServices.AdicionarFavorito(produtoId);
            return resp.Data;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoverFavoritoServico(int produtoId, IApiService apiServices, IUserSessionService userSessionService)
    {
        await RemoveProdutoFavoritoPorId(produtoId);

        if (!await userSessionService.IsUserLoggedIn())
            return true;

        try
        {
            var favoritosApi = await apiServices.GetFavoritos();
            if (!favoritosApi.Success)
                return false;

            var existeNaApi = favoritosApi.Data != null && favoritosApi.Data.Any(f => f.ProdutoId == produtoId);
            if (!existeNaApi)
                return true;

            var resp = await apiServices.RemoverFavorito(produtoId);
            return resp.Data;
        }
        catch
        {
            return false;
        }
    }
}
