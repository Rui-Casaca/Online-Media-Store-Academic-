namespace MyMedia.Api.Repositories.Implementations;

public sealed class CategoriaRepository : ICategoriaRepository
{
    private readonly ApplicationDbContext _context;

    public CategoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Categoria>> ObterCategoriasAsync(CancellationToken ct = default)
        => _context.Categorias.AsNoTracking().ToListAsync(ct);

    public Task<Categoria?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => _context.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
}
