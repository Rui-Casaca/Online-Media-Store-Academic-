namespace MyMedia.Api.Repositories.Implementations;

public sealed class FavoritoRepository : IFavoritoRepository
{
    private readonly ApplicationDbContext _context;

    public FavoritoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Favorito>> ObterFavoritosDoClienteAsync(string clienteId, CancellationToken ct = default)
        => _context.Favoritos.AsNoTracking()
            .Where(f => f.ClienteId == clienteId)
            .ToListAsync(ct);

    public async Task<bool> AdicionarAsync(string clienteId, int produtoId, CancellationToken ct = default)
    {
        var existe = await _context.Favoritos
            .AnyAsync(f => f.ClienteId == clienteId && f.ProdutoId == produtoId, ct);

        if (existe) return true;

        _context.Favoritos.Add(new Favorito
        {
            ClienteId = clienteId,
            ProdutoId = produtoId
        });

        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoverAsync(string clienteId, int produtoId, CancellationToken ct = default)
    {
        var fav = await _context.Favoritos
            .FirstOrDefaultAsync(f => f.ClienteId == clienteId && f.ProdutoId == produtoId, ct);

        if (fav is null) return true;

        _context.Favoritos.Remove(fav);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
