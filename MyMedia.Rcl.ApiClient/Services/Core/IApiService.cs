namespace MyMedia.Rcl.ApiClient.Services.Core;

public interface IApiService
{
    Task<ApiResponse<bool>> Login(LoginModel model);
    Task<ApiResponse<bool>> LoginFornecedor(LoginModel model);
    Task<ApiResponse<bool>> RegistarUtilizador(RegisterModel model);
    Task<ApiResponse<bool>> RegistarFornecedor(RegisterFornecedorModel model);

    Task<ApiResponse<UtilizadorDTO>> ObterDadosUtilizadorAsync();
    Task<ApiResponse<bool>> EditarDadosUtilizadorAsync(UtilizadorDTO utilizador);
    Task<ApiResponse<UtilizadorEstadoDTO>> VerificarEstadoUtilizador(string utilizadorId);

    Task<List<CategoriaDTO>?> GetCategorias();
    Task<ApiResponse<ProdutoDTO>> ObterProdutoPorId(int produtoId);
    Task<List<ProdutoDTO>?> GetProdutosEspecificos(string tipo, int id);
    Task<List<ProdutoDTO>?> GetListagensClienteAsync(int? categoriaId = null);

    Task<ApiResponse<List<ProdutoFavorito>>> GetFavoritos();
    Task<ApiResponse<bool>> AdicionarFavorito(int produtoId);
    Task<ApiResponse<bool>> RemoverFavorito(int produtoId);

    // CARRINHO
    Task<ApiResponse<List<ItemCarrinhoDTO>>> GetCarrinhoCompras();
    Task<ApiResponse<bool>> AdicionarProdutoCarrinho(ItemCarrinhoDTO itemCarrinhoCompra);
    Task<ApiResponse<bool>> RemoverProdutoCarrinho(int produtoId);
    Task<ApiResponse<bool>> AtualizarQuantidadeProdutoCarrinho(int produtoId, decimal novaQuantidade);
    Task<ApiResponse<bool>> LimparCarrinhoCompras();

    Task<ApiResponse<EncomendaCriadaDTO>> CriarEncomendaAsync(EncomendaDTO encomenda);
    Task<ApiResponse<List<EncomendaViewDTO>>> ObterEncomendasDoUserAsync();
    Task<ApiResponse<bool>> CancelarEncomendaAsync(int encomendaId);
    Task<ApiResponse<bool>> PagarEncomendaAsync(int encomendaId);

    Task<List<ProdutoDTO>?> GetProdutosFornecedorAsync(string fornecedorId, bool incluirInativos);
    Task<ApiResponse<ProdutoDTO>> CriarProdutoAsync(ProdutoDTO produto);
    Task<ApiResponse<ProdutoDTO>> AtualizarProdutoAsync(ProdutoDTO produto);
    Task<ApiResponse<bool>> RemoverProdutoAsync(int produtoId);

    Task<ApiResponse<List<VendaFornecedorLinhaViewDTO>>> ObterHistoricoVendasFornecedorAsync(
    bool incluirNaoPagas = false,
    bool incluirCanceladas = false);

    Task<List<ModoEntregaDTO>?> GetModosEntrega();
}
