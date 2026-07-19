namespace MyMedia.Rcl.ApiClient.Services.Carrinho;

public class CarrinhoComprasTemporarioService : ICarrinhosComprasTemporarioServices
{
    private HashSet<ItemCarrinhoDTO> _produtosCarrinho = new();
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

    public CarrinhoComprasTemporarioService(ILocalStorageService localStorageService)
    {
        _localStorageService = localStorageService;
    }

    private async Task<HashSet<ItemCarrinhoDTO>> GetLocalProdutosCarrinho()
    {
        string? result = null;

        try { result = await _localStorageService.GetItemAsStringAsync("carrinho").AsTask(); }
        catch {}

        if (string.IsNullOrEmpty(result))
            return new HashSet<ItemCarrinhoDTO>();

        return JsonSerializer.Deserialize<HashSet<ItemCarrinhoDTO>>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new HashSet<ItemCarrinhoDTO>();
    }

    private Task GuardarCarrinho(HashSet<ItemCarrinhoDTO> carrinho) =>
        _localStorageService.SetItemAsync("carrinho", carrinho).AsTask();

    public async Task<IEnumerable<ItemCarrinhoDTO>> GetProdutosCarrinho()
    {
        _produtosCarrinho = await GetLocalProdutosCarrinho();
        return _produtosCarrinho;
    }

    public int getNumeroProdutosCarrinho() => _produtosCarrinho.Count;

    public async Task AdicionarProdutoCarrinho(IApiService apiServices, IUserSessionService userSessionService, ItemCarrinhoDTO item)
    {
        if (_produtosCarrinho.Count == 0)
            _produtosCarrinho = await GetLocalProdutosCarrinho();

        if (!await userSessionService.IsUserLoggedIn())
        {
            await AtualizarCarrinhoLocal(item);
            return;
        }

        var resposta = await apiServices.GetCarrinhoCompras();
        var carrinhoApi = resposta.Data ?? new List<ItemCarrinhoDTO>();
        var existente = carrinhoApi.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);

        if (existente != null)
        {
            var novaQtd = existente.Quantidade + item.Quantidade;
            var result = await apiServices.AtualizarQuantidadeProdutoCarrinho(item.ProdutoId, novaQtd);
            if (result.Data == false) throw new Exception(result.ErrorMessage);
        }
        else
        {
            var result = await apiServices.AdicionarProdutoCarrinho(item);
            if (result.Data == false) throw new Exception(result.ErrorMessage);
        }

        await AtualizarCarrinhoLocal(item);
    }

    private async Task AtualizarCarrinhoLocal(ItemCarrinhoDTO item)
    {
        if (_produtosCarrinho.Count == 0)
            _produtosCarrinho = await GetLocalProdutosCarrinho();

        var existente = _produtosCarrinho.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);
        if (existente != null) existente.Quantidade += item.Quantidade;
        else _produtosCarrinho.Add(item);

        await GuardarCarrinho(_produtosCarrinho);
        Notify(); 
    }

    public async Task RemoveProdutoCarrinho(IApiService apiServices, IUserSessionService userSessionService, ItemCarrinhoDTO item)
    {
        if (_produtosCarrinho.Count == 0)
            _produtosCarrinho = await GetLocalProdutosCarrinho();

        var existente = _produtosCarrinho.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);
        if (existente == null) return;

        _produtosCarrinho.Remove(existente);
        await GuardarCarrinho(_produtosCarrinho);
        Notify();

        if (await userSessionService.IsUserLoggedIn())
        {
            try { await apiServices.RemoverProdutoCarrinho(item.ProdutoId); }
            catch {}
        }
    }


    public async Task RemoveProdutoCarrinhoPorId(IApiService apiServices, IUserSessionService userSessionService, int idProduto)
    {
        if (_produtosCarrinho.Count == 0)
            _produtosCarrinho = await GetLocalProdutosCarrinho();

        var produto = _produtosCarrinho.FirstOrDefault(p => p.ProdutoId == idProduto);
        if (produto == null) return;

        _produtosCarrinho.Remove(produto);
        await GuardarCarrinho(_produtosCarrinho);
        Notify();

        if (await userSessionService.IsUserLoggedIn())
        {
            try { await apiServices.RemoverProdutoCarrinho(idProduto); }
            catch {}
        }
    }


    public async Task LimparProdutosCarrinho()
    {
        _produtosCarrinho.Clear();
        await _localStorageService.RemoveItemAsync("carrinho").AsTask();
        Notify();
    }

    public async Task RestoreCarrinhoDesatualizado() => await LimparProdutosCarrinho();

    public async Task IncrementarQuantidade(IApiService apiServices, IUserSessionService userSessionService, int produtoId)
    {
        var clienteId = "";

        if (await userSessionService.IsUserLoggedIn())
        {
            var token = await userSessionService.GetToken();
            clienteId = token?.UtilizadorId ?? "";
        }

        var item = new ItemCarrinhoDTO
        {
            ProdutoId = produtoId,
            Quantidade = 1,
            ClienteId = clienteId
        };

        await AdicionarProdutoCarrinho(apiServices, userSessionService, item);
    }

    public async Task DecrementarQuantidade(IApiService apiServices, IUserSessionService userSessionService, int produtoId)
    {
        if (_produtosCarrinho.Count == 0)
            _produtosCarrinho = await GetLocalProdutosCarrinho();

        var produto = _produtosCarrinho.FirstOrDefault(p => p.ProdutoId == produtoId);
        if (produto == null) return;

        if (produto.Quantidade > 1)
        {
            produto.Quantidade--;
        }
        else
        {
            _produtosCarrinho.Remove(produto);
        }

        await GuardarCarrinho(_produtosCarrinho);
        Notify();

        if (await userSessionService.IsUserLoggedIn())
        {
            try
            {
                if (produto.Quantidade > 0)
                    await apiServices.AtualizarQuantidadeProdutoCarrinho(produtoId, produto.Quantidade);
                else
                    await apiServices.RemoverProdutoCarrinho(produtoId);
            }
            catch
            {}
        }
    }
    public async Task SincronizarCarrinhoComprasComAPI(IApiService apiServices, IUserSessionService userSessionService, bool isUserLoggedIn)
    {
        if (!isUserLoggedIn) return;

        await RunBatch(async () =>
        {
            var carrinhoLocal = (await GetProdutosCarrinho()).ToList();
            var carrinhoApiResp = await apiServices.GetCarrinhoCompras();
            var carrinhoApi = carrinhoApiResp.Data ?? new List<ItemCarrinhoDTO>();

            foreach (var item in carrinhoLocal)
            {
                var apiItem = carrinhoApi.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);
                if (apiItem == null)
                    await apiServices.AdicionarProdutoCarrinho(item);
                else if (apiItem.Quantidade != item.Quantidade)
                    await apiServices.AtualizarQuantidadeProdutoCarrinho(item.ProdutoId, item.Quantidade);
            }

            _produtosCarrinho.Clear();

            var atualizado = await apiServices.GetCarrinhoCompras();
            if (atualizado.Data != null)
                foreach (var item in atualizado.Data)
                    _produtosCarrinho.Add(item);

            await GuardarCarrinho(_produtosCarrinho);
        });

    }
}
