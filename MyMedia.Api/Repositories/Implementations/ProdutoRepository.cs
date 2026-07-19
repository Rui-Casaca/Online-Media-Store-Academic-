namespace MyMedia.Api.Repositories.Implementations;

public sealed class ProdutoRepository : IProdutoRepository
{
    private readonly ApplicationDbContext _context;

    public ProdutoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Produto>> ObterTodosAsync(CancellationToken ct = default)
        => _context.Produtos.AsNoTracking().ToListAsync(ct);

    public Task<Produto?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => _context.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Produto>> ObterPorCategoriaAsync(int categoriaId, CancellationToken ct = default)
        => _context.Produtos.AsNoTracking()
            .Where(p => EF.Property<int>(p, "CategoriaId") == categoriaId)
            .ToListAsync(ct);

    public Task<List<Produto>> ObterProdutosDoFornecedorAsync(string fornecedorId, CancellationToken ct = default)
        => _context.Produtos.AsNoTracking()
            .Where(p => EF.Property<string>(p, "FornecedorId") == fornecedorId)
            .ToListAsync(ct);

    public async Task<Produto> CriarAsync(Produto produto, CancellationToken ct = default)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync(ct);
        return produto;
    }

    public async Task<bool> AtualizarAsync(Produto produto, CancellationToken ct = default)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoverAsync(int id, CancellationToken ct = default)
    {
        var p = await _context.Produtos.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return false;

        _context.Produtos.Remove(p);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
