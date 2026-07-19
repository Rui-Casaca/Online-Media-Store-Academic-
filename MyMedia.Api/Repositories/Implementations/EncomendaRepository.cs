namespace MyMedia.Api.Repositories.Implementations;

public sealed class EncomendaRepository : IEncomendaRepository
{
    private readonly ApplicationDbContext _context;

    public EncomendaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Encomenda>> ObterEncomendasDoClienteAsync(string clienteId, CancellationToken ct = default)
        => _context.Encomendas.AsNoTracking()
            .Include(e => e.ProdutosEncomendados)
            .Where(e => e.ClienteId == clienteId)
            .OrderByDescending(e => e.Data)
            .ToListAsync(ct);

    public async Task<int> CriarEncomendaAsync(string clienteId, EncomendaDTO pedido, CancellationToken ct = default)
    {
        if (pedido?.Morada is null || pedido.Itens is null || pedido.Itens.Count == 0)
            throw new InvalidOperationException("A encomenda deve ter morada e pelo menos 1 item.");

        var produtoIds = pedido.Itens.Select(i => i.ProdutoId).Distinct().ToList();
        var produtos = await _context.Produtos
            .Where(p => produtoIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        foreach (var item in pedido.Itens)
        {
            if (!produtos.TryGetValue(item.ProdutoId, out var produto))
                throw new InvalidOperationException($"Produto {item.ProdutoId} não existe.");

            var disponivel = true;
            try { disponivel = EF.Property<bool>(produto, "Disponivel"); } catch { }

            if (!disponivel)
                throw new InvalidOperationException($"Produto {item.ProdutoId} não está disponível.");

            try
            {
                var stock = EF.Property<decimal>(produto, "EmStock");
                if (stock < item.Quantidade)
                    throw new InvalidOperationException($"Stock insuficiente para produto {item.ProdutoId}.");
            }
            catch {}
        }

        var encomenda = new Encomenda
        {
            ClienteId = clienteId,
            Rua = pedido.Morada.Rua!,
            Localidade1 = pedido.Morada.Localidade1!,
            CodigoPostal = pedido.Morada.CodigoPostal!,
            Cidade = pedido.Morada.Cidade!,
            Pais = pedido.Morada.Pais!,
            Estado = EstadoEncomenda.Pendente,
            PagamentoEfetuado = false,
            PagamentoConfirmadoInternamente = false,
            Data = DateTime.UtcNow
        };

        foreach (var item in pedido.Itens)
        {
            var produto = produtos[item.ProdutoId];

            var precoUnitario = 0m;
            try
            {
                var precoBase = EF.Property<decimal>(produto, "PrecoBase");
                var perc = 0m;
                try { perc = EF.Property<decimal?>(produto, "PercentagemPlataforma") ?? 0m; } catch { }
                precoUnitario = precoBase * (1m + perc / 100m);
            }
            catch
            {
                try { precoUnitario = EF.Property<decimal>(produto, "Preco"); } catch { precoUnitario = 0m; }
            }

            var itemEntity = new EncomendaItem
            {
                ProdutoId = produto.Id,
                Quantidade = item.Quantidade,
                Preco = precoUnitario * item.Quantidade
            };

            encomenda.ProdutosEncomendados.Add(itemEntity);

            try
            {
                var stock = EF.Property<decimal>(produto, "EmStock");
                stock -= item.Quantidade;
                _context.Entry(produto).Property("EmStock").CurrentValue = stock;

                if (stock <= 0)
                {
                    _context.Entry(produto).Property("Disponivel").CurrentValue = false;
                }
            }
            catch { }
        }

        _context.Encomendas.Add(encomenda);

        var carrinho = await _context.CarrinhosCompras.Where(c => c.ClienteId == clienteId).ToListAsync(ct);
        if (carrinho.Count > 0)
            _context.CarrinhosCompras.RemoveRange(carrinho);

        await _context.SaveChangesAsync(ct);
        return encomenda.Id;
    }

    public async Task<bool> PagarAsync(string clienteId, int encomendaId, CancellationToken ct = default)
    {
        var encomenda = await _context.Encomendas
            .FirstOrDefaultAsync(e => e.Id == encomendaId && e.ClienteId == clienteId, ct);

        if (encomenda is null) return false;

        encomenda.PagamentoEfetuado = true;
        encomenda.PagamentoConfirmadoInternamente = true;

        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CancelarAsync(string clienteId, int encomendaId, CancellationToken ct = default)
    {
        var encomenda = await _context.Encomendas
            .Include(e => e.ProdutosEncomendados)
            .FirstOrDefaultAsync(e => e.Id == encomendaId && e.ClienteId == clienteId, ct);

        if (encomenda is null) return false;

        if (encomenda.Estado == EstadoEncomenda.Cancelada) return true;
        if (encomenda.Estado == EstadoEncomenda.Enviada)
            throw new InvalidOperationException("Não é possível cancelar uma encomenda já enviada.");

        foreach (var item in encomenda.ProdutosEncomendados)
        {
            var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == item.ProdutoId, ct);
            if (produto is null) continue;

            try
            {
                var stock = EF.Property<decimal>(produto, "EmStock");
                stock += item.Quantidade;
                _context.Entry(produto).Property("EmStock").CurrentValue = stock;
                if (stock > 0) _context.Entry(produto).Property("Disponivel").CurrentValue = true;
            }
            catch { }
        }

        encomenda.Estado = EstadoEncomenda.Cancelada;
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
