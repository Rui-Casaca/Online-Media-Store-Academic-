namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class VendasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VendasController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("nameid") ??
        User.FindFirstValue("sub");

    private async Task<bool> CurrentFornecedorIsActiveAsync(string userId)
    {
        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        return user != null && string.Equals(user.Estado, EstadoUtilizador.Activo, StringComparison.OrdinalIgnoreCase);
    }

    [HttpGet("meus")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<IEnumerable<VendaFornecedorLinhaDTO>>> GetHistoricoVendasFornecedor(
        [FromQuery] bool incluirNaoPagas = false,
        [FromQuery] bool incluirCanceladas = false)
    {
        var fornecedorId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(fornecedorId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentFornecedorIsActiveAsync(fornecedorId))
            return StatusCode(StatusCodes.Status403Forbidden, "Conta pendente de validação. Não é possível consultar vendas.");

        var query = _context.EncomendaItems
            .AsNoTracking()
            .Where(i => i.Produto.FornecedorId == fornecedorId);

        if (!incluirNaoPagas)
            query = query.Where(i => i.Encomenda.PagamentoEfetuado && i.Encomenda.PagamentoConfirmadoInternamente);

        if (!incluirCanceladas)
            query = query.Where(i => i.Encomenda.Estado != EstadoEncomenda.Cancelada);

        var linhas = await query
            .OrderByDescending(i => i.Encomenda.Data)
            .ThenByDescending(i => i.EncomendaId)
            .ThenBy(i => i.NomeProduto)
            .Select(i => new VendaFornecedorLinhaDTO
            {
                EncomendaId = i.EncomendaId,
                Data = i.Encomenda.Data,
                Estado = i.Encomenda.Estado,

                PagamentoEfetuado = i.Encomenda.PagamentoEfetuado,
                PagamentoConfirmadoInternamente = i.Encomenda.PagamentoConfirmadoInternamente,

                ProdutoId = i.ProdutoId,
                NomeProduto = i.NomeProduto,
                NomeCategoria = i.NomeCategoria,

                Quantidade = i.Quantidade,

                PrecoUnitario = (i.PrecoUnitario != 0m ? i.PrecoUnitario : i.Preco),
                TotalLinha = (i.PrecoUnitario != 0m ? i.PrecoUnitario : i.Preco) * i.Quantidade
            })
            .ToListAsync();

        foreach (var l in linhas)
        {
            l.PrecoUnitario = Math.Round(l.PrecoUnitario, 2, MidpointRounding.AwayFromZero);
            l.TotalLinha = Math.Round(l.TotalLinha, 2, MidpointRounding.AwayFromZero);
        }

        return Ok(linhas);
    }
}
