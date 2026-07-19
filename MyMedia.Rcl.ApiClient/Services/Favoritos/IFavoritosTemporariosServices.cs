namespace MyMedia.Rcl.ApiClient.Services.Favoritos;

public interface IFavoritosTemporariosServices
{
    event Action? OnChange;
    Task AdicionarProdutoFavorito(ProdutoFavorito produtoFavorito);
    Task RemoveProdutoFavorito(ProdutoFavorito produtoFavorito);
    Task RemoveProdutoFavoritoPorId(int id);
    Task<IEnumerable<ProdutoFavorito>> GetProdutosFavoritos();
    Task LimparProdutosFavoritos();
    int getNumeroProdutosFavoritos();
    Task SincronizarFavoritosComAPI(IApiService apiServices, bool isUserLoggedIn);
    Task<bool> RemoverFavoritoServico(int produtoId, IApiService apiServices, IUserSessionService userSessionService);
    Task<bool> AdicionarFavoritoServico(int produtoId, IApiService apiServices, IUserSessionService userSessionService);
}
