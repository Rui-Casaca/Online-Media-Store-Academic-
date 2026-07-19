namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Cliente")]
public class CarrinhosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CarrinhosController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("nameid") ??
        User.FindFirstValue("sub");

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarrinhoCompras>>> GetUserCarrinhoItems()
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var carrinhoItems = await _context.CarrinhosCompras
            .AsNoTracking()
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync();

        return Ok(carrinhoItems);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCarrinho([FromBody] ItemCarrinhoDTO itemCarrinhoCompra)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        if (itemCarrinhoCompra.Quantidade <= 0)
            return BadRequest("Quantidade inválida.");

        var produto = await _context.Produtos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == itemCarrinhoCompra.ProdutoId);

        if (produto is null)
            return NotFound("Produto não encontrado.");

        if (produto.ApenasListagem)
            return BadRequest("Este produto é apenas para listagem e não pode ser comprado.");

        if (produto.Estado != EstadoProduto.Activo || !produto.Disponivel)
            return BadRequest("Produto não está disponível.");

        if (produto.EmStock < itemCarrinhoCompra.Quantidade)
            return BadRequest("Stock insuficiente.");

        var itemExistente = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == itemCarrinhoCompra.ProdutoId);

        if (itemExistente is null)
        {
            _context.CarrinhosCompras.Add(new CarrinhoCompras
            {
                ClienteId = clienteId,
                ProdutoId = itemCarrinhoCompra.ProdutoId,
                Quantidade = itemCarrinhoCompra.Quantidade
            });
        }
        else
        {
            itemExistente.Quantidade += itemCarrinhoCompra.Quantidade;
        }

        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpDelete("{produtoId:int}")]
    public async Task<IActionResult> RemoveFromCarrinho([FromRoute] int produtoId)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var itemCarrinho = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == produtoId);

        if (itemCarrinho is null)
            return NotFound("Produto não existe no carrinho.");

        _context.CarrinhosCompras.Remove(itemCarrinho);
        await _context.SaveChangesAsync();

        return Ok(true);
    }

    [HttpPut("{produtoId:int}/quantidade")]
    public async Task<IActionResult> AtualizarQuantidade([FromRoute] int produtoId, [FromBody] AtualizarQuantidadeRequest request)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var novaQtd = request?.NovaQuantidade ?? request?.Quantidade;
        if (novaQtd is null)
            return BadRequest("Payload inválido. Envie { novaQuantidade: X }.");

        var itemCarrinho = await _context.CarrinhosCompras
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProdutoId == produtoId);

        if (itemCarrinho is null)
            return NotFound("Produto não existe no carrinho.");

        if (novaQtd <= 0)
            _context.CarrinhosCompras.Remove(itemCarrinho);
        else
            itemCarrinho.Quantidade = novaQtd.Value;

        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPut("{produtoId:int}")]
    public Task<IActionResult> UpdateItemQuantity([FromRoute] int produtoId, [FromQuery(Name = "novaQuantidade")] decimal novaQuantidade)
        => AtualizarQuantidade(produtoId, new AtualizarQuantidadeRequest { NovaQuantidade = novaQuantidade });

    [HttpDelete("limpar")]
    public async Task<IActionResult> ClearAllItemsFromCarrinho()
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var itemsToRemove = await _context.CarrinhosCompras
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync();

        if (itemsToRemove.Count == 0)
            return Ok(true);

        _context.CarrinhosCompras.RemoveRange(itemsToRemove);
        await _context.SaveChangesAsync();

        return Ok(true);
    }

    [HttpDelete]
    public Task<IActionResult> ClearAllItemsFromCarrinhoOld()
        => ClearAllItemsFromCarrinho();
}
