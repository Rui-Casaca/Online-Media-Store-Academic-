namespace MyMedia.Api.Repositories.Interfaces;

public interface IFavoritoRepository
{
    Task<List<Favorito>> ObterFavoritosDoClienteAsync(string clienteId, CancellationToken ct = default);
    Task<bool> AdicionarAsync(string clienteId, int produtoId, CancellationToken ct = default);
    Task<bool> RemoverAsync(string clienteId, int produtoId, CancellationToken ct = default);
}
