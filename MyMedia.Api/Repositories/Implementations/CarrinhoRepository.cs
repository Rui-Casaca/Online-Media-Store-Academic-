namespace MyMedia.Api.Repositories.Implementations;

public sealed class CarrinhoRepository : ICarrinhoRepository
{
    private readonly ApplicationDbContext _context;

    public CarrinhoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<CarrinhoCompras>> ObterCarrinhoAsync(string clienteId, CancellationToken ct = default)
        => _context.CarrinhosCompras.AsNoTracking()
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync(ct);

    public async Task<bool> AdicionarAsync(string clienteId, int produtoId, decimal quantidade, CancellationToken ct = default)
    {
        if (quantidade <= 0) return false;

        var item = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == produtoId, ct);

        if (item is null)
        {
            _context.CarrinhosCompras.Add(new CarrinhoCompras
            {
                ClienteId = clienteId,
                ProdutoId = produtoId,
                Quantidade = quantidade
            });
        }
        else
        {
            item.Quantidade += quantidade;
        }

        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoverAsync(string clienteId, int produtoId, CancellationToken ct = default)
    {
        var item = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == produtoId, ct);

        if (item is null) return true;

        _context.CarrinhosCompras.Remove(item);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> AtualizarQuantidadeAsync(string clienteId, int produtoId, decimal quantidade, CancellationToken ct = default)
    {
        var item = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == produtoId, ct);

        if (item is null) return false;

        if (quantidade <= 0)
            _context.CarrinhosCompras.Remove(item);
        else
            item.Quantidade = quantidade;

        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> LimparAsync(string clienteId, CancellationToken ct = default)
    {
        var items = await _context.CarrinhosCompras
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync(ct);

        if (items.Count == 0) return true;

        _context.CarrinhosCompras.RemoveRange(items);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
