namespace MyMedia.Api.Repositories.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> ObterTodosAsync(CancellationToken ct = default);
    Task<Produto?> ObterPorIdAsync(int id, CancellationToken ct = default);

    Task<List<Produto>> ObterPorCategoriaAsync(int categoriaId, CancellationToken ct = default);

    Task<List<Produto>> ObterProdutosDoFornecedorAsync(string fornecedorId, CancellationToken ct = default);

    Task<Produto> CriarAsync(Produto produto, CancellationToken ct = default);
    Task<bool> AtualizarAsync(Produto produto, CancellationToken ct = default);
    Task<bool> RemoverAsync(int id, CancellationToken ct = default);
}
