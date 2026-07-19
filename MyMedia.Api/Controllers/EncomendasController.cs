namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Cliente")]
public class EncomendasController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EncomendasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("nameid") ??
        User.FindFirstValue("sub");

    private static decimal PrecoFinal(Produto p)
    {
        const decimal Iva = 0.23m; // 23%

        var perc = p.PercentagemPlataforma ?? 0m;
        var precoSemIva = p.PrecoBase * (1m + (perc / 100m));
        var precoComIva = precoSemIva * (1m + Iva);

        return Math.Round(precoComIva, 2, MidpointRounding.AwayFromZero);
    }

    private async Task<bool> CurrentUserIsActiveAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return false;
        return string.Equals(user.Estado, EstadoUtilizador.Activo, StringComparison.OrdinalIgnoreCase);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EncomendaViewDTO>>> GetEncomendasDoCliente()
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentUserIsActiveAsync(clienteId))
            return Forbid("Utilizador não está activo.");

        var encomendas = await _context.Encomendas
            .AsNoTracking()
            .Include(e => e.ModoEntrega)               
            .Include(e => e.ProdutosEncomendados)
            .Where(e => e.ClienteId == clienteId)
            .OrderByDescending(e => e.Data)
            .ToListAsync();

        var dto = encomendas.Select(e => new EncomendaViewDTO
        {
            Id = e.Id,
            Data = e.Data,
            Estado = e.Estado,
            PagamentoEfetuado = e.PagamentoEfetuado,
            PagamentoConfirmadoInternamente = e.PagamentoConfirmadoInternamente,

            Rua = e.Rua,
            Localidade1 = e.Localidade1,
            CodigoPostal = e.CodigoPostal,
            Cidade = e.Cidade,
            Pais = e.Pais,

            ModoEntregaId = e.ModoEntregaId,
            ModoEntrega = e.ModoEntrega == null ? null : new ModoEntregaDTO
            {
                Id = e.ModoEntrega.Id,
                Nome = e.ModoEntrega.Nome,
                Detalhe = e.ModoEntrega.Detalhe
            },

            ProdutosEncomendados = e.ProdutosEncomendados.Select(i => new EncomendaItemViewDTO
            {
                ProdutoId = i.ProdutoId,
                NomeProduto = i.NomeProduto,
                DetalheProduto = i.DetalheProduto,
                NomeCategoria = i.NomeCategoria,
                Quantidade = i.Quantidade,
                Preco = (i.PrecoUnitario != 0m ? i.PrecoUnitario : i.Preco),
                ModoEntrega = i.ModoEntrega
            }).ToList()
        }).ToList();

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<EncomendaCriadaDTO>> CriarEncomenda([FromBody] EncomendaDTO pedido)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentUserIsActiveAsync(clienteId))
            return Forbid("Utilizador não está activo.");

        if (pedido?.Morada is null || pedido.Itens is null || pedido.Itens.Count == 0)
            return BadRequest("A encomenda deve ter morada e pelo menos 1 item.");

        var itensAgrupados = pedido.Itens
            .Where(i => i.Quantidade > 0)
            .GroupBy(i => i.ProdutoId)
            .Select(g => new { ProdutoId = g.Key, Quantidade = g.Sum(x => x.Quantidade) })
            .ToList();

        if (itensAgrupados.Count == 0)
            return BadRequest("A encomenda deve ter pelo menos 1 item com quantidade > 0.");

        var produtoIds = itensAgrupados.Select(i => i.ProdutoId).Distinct().ToList();

        var produtos = await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .Where(p => produtoIds.Contains(p.Id))
            .ToListAsync();

        var dict = produtos.ToDictionary(p => p.Id);

        foreach (var item in itensAgrupados)
        {
            if (!dict.TryGetValue(item.ProdutoId, out var produto))
                return BadRequest($"Produto {item.ProdutoId} não existe.");

            if (produto.ApenasListagem)
                return BadRequest("Produto apenas para listagem (não está à venda).");

            if (produto.Estado != EstadoProduto.Activo)
                return BadRequest("Produto não está activo.");

            if (!produto.Disponivel)
                return BadRequest($"Produto '{produto.Nome}' não está disponível.");

            if (produto.EmStock < item.Quantidade)
                return BadRequest($"Stock insuficiente para '{produto.Nome}'.");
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

        decimal total = 0m;

        foreach (var item in itensAgrupados)
        {
            var produto = dict[item.ProdutoId];

            var precoUnit = PrecoFinal(produto);
            total += precoUnit * item.Quantidade;

            encomenda.ProdutosEncomendados.Add(new EncomendaItem
            {
                ProdutoId = produto.Id,
                Quantidade = item.Quantidade,

                PrecoUnitario = precoUnit,
                Preco = precoUnit,

                NomeProduto = produto.Nome ?? string.Empty,
                DetalheProduto = produto.Detalhe ?? string.Empty,
                NomeCategoria = produto.Categoria?.Nome ?? string.Empty,
                ModoEntrega = produto.ModoEntrega?.Nome ?? string.Empty,
                DetalheModoEntrega = produto.ModoEntrega?.Detalhe
            });

            produto.EmStock -= item.Quantidade;
            if (produto.EmStock <= 0)
            {
                produto.EmStock = Math.Max(0, produto.EmStock);
                produto.Disponivel = false;
            }
        }

        _context.Encomendas.Add(encomenda);

        var carrinhoItems = await _context.CarrinhosCompras
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync();

        if (carrinhoItems.Count > 0)
            _context.CarrinhosCompras.RemoveRange(carrinhoItems);

        await _context.SaveChangesAsync();

        return Ok(new EncomendaCriadaDTO
        {
            EncomendaId = encomenda.Id,
            PrecoTotal = Math.Round(total, 2, MidpointRounding.AwayFromZero)
        });
    }

    [HttpPost("{encomendaId:int}/pagar")]
    public async Task<IActionResult> PagarEncomenda([FromRoute] int encomendaId)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentUserIsActiveAsync(clienteId))
            return Forbid("Utilizador não está activo.");

        var encomenda = await _context.Encomendas.FirstOrDefaultAsync(e => e.Id == encomendaId && e.ClienteId == clienteId);
        if (encomenda is null)
            return NotFound("Encomenda não encontrada.");

        if (encomenda.Estado == EstadoEncomenda.Cancelada)
            return BadRequest("Encomenda está cancelada.");

        encomenda.PagamentoEfetuado = true;
        encomenda.PagamentoConfirmadoInternamente = true;

        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPost("{encomendaId:int}/cancelar")]
    public async Task<IActionResult> CancelarEncomenda([FromRoute] int encomendaId)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentUserIsActiveAsync(clienteId))
            return Forbid("Utilizador não está activo.");

        var encomenda = await _context.Encomendas
            .Include(e => e.ProdutosEncomendados)
            .FirstOrDefaultAsync(e => e.Id == encomendaId && e.ClienteId == clienteId);

        if (encomenda is null)
            return NotFound("Encomenda não encontrada.");

        if (encomenda.Estado == EstadoEncomenda.Cancelada)
            return Ok(true);

        if (encomenda.Estado == EstadoEncomenda.Enviada)
            return BadRequest("Não é possível cancelar uma encomenda já enviada.");

        foreach (var item in encomenda.ProdutosEncomendados)
        {
            var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == item.ProdutoId);
            if (produto is not null)
            {
                produto.EmStock += item.Quantidade;
                if (produto.EmStock > 0)
                    produto.Disponivel = true;
            }
        }

        encomenda.Estado = EstadoEncomenda.Cancelada;
        await _context.SaveChangesAsync();

        return Ok(true);
    }
}
