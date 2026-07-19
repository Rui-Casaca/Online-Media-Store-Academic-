namespace MyMedia.Api.Repositories.Interfaces;

public interface ICarrinhoRepository
{
    Task<List<CarrinhoCompras>> ObterCarrinhoAsync(string clienteId, CancellationToken ct = default);
    Task<bool> AdicionarAsync(string clienteId, int produtoId, decimal quantidade, CancellationToken ct = default);
    Task<bool> RemoverAsync(string clienteId, int produtoId, CancellationToken ct = default);
    Task<bool> AtualizarQuantidadeAsync(string clienteId, int produtoId, decimal quantidade, CancellationToken ct = default);
    Task<bool> LimparAsync(string clienteId, CancellationToken ct = default);
}
