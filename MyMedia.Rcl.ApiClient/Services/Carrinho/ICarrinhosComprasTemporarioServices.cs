namespace MyMedia.Rcl.ApiClient.Services.Carrinho;

public interface ICarrinhosComprasTemporarioServices
{
    event Action? OnChange;

    Task AdicionarProdutoCarrinho(IApiService apiServices, IUserSessionService userSessionService, ItemCarrinhoDTO item);
    Task RemoveProdutoCarrinho(IApiService apiServices, IUserSessionService userSessionService, ItemCarrinhoDTO item);
    Task RemoveProdutoCarrinhoPorId(IApiService apiServices, IUserSessionService userSessionService, int idProduto);

    Task<IEnumerable<ItemCarrinhoDTO>> GetProdutosCarrinho();
    Task LimparProdutosCarrinho();
    Task RestoreCarrinhoDesatualizado();

    int getNumeroProdutosCarrinho();
    Task IncrementarQuantidade(IApiService apiServices, IUserSessionService userSessionService, int produtoId);
    Task DecrementarQuantidade(IApiService apiServices, IUserSessionService userSessionService, int produtoId);

    Task SincronizarCarrinhoComprasComAPI(IApiService apiServices, IUserSessionService userSessionService, bool isUserLoggedIn);
}
