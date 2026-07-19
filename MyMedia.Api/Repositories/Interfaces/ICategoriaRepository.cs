namespace MyMedia.Api.Repositories.Interfaces;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ObterCategoriasAsync(CancellationToken ct = default);
    Task<Categoria?> ObterPorIdAsync(int id, CancellationToken ct = default);
}
