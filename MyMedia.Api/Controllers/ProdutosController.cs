namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProdutosController(ApplicationDbContext context)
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

    private static decimal CalcularPrecoFinal(Produto p)
    {
        const decimal Iva = 0.23m; // 23%

        var perc = p.PercentagemPlataforma ?? 0m;
        var precoSemIva = p.PrecoBase * (1m + (perc / 100m));
        var precoComIva = precoSemIva * (1m + Iva);

        return Math.Round(precoComIva, 2, MidpointRounding.AwayFromZero);
    }

    private static ProdutoDTO MapToDto(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Detalhe = p.Detalhe,
        Origem = p.Origem,
        UrlImagem = p.UrlImagem,
        Imagem = p.Imagem,
        Preco = p.ApenasListagem ? null : CalcularPrecoFinal(p),
        Disponivel = p.Disponivel,
        QtdEmStock = p.EmStock,

        Promocao = p.Promocao,
        MaisVendido = p.MaisVendido,
        CategoriaId = p.CategoriaId,
        ModoEntregaId = p.ModoEntregaId,

        Categoria = p.Categoria is null ? null : new CategoriaDTO
        {
            Id = p.Categoria.Id,
            Nome = p.Categoria.Nome ?? string.Empty,
            CategoriaPaiId = p.Categoria.CategoriaPaiId
        },
        ModoEntrega = p.ModoEntrega is null ? null : new ModoEntregaDTO
        {
            Id = p.ModoEntrega.Id,
            Nome = p.ModoEntrega.Nome,
            Detalhe = p.ModoEntrega.Detalhe
        },
        Estado = p.Estado.ToString(),
        PercentagemPlataforma = p.PercentagemPlataforma,
        ApenasListagem = p.ApenasListagem,
        ParaAluguer = p.ParaAluguer
    };

    [HttpGet("cliente")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosCliente([FromQuery] int? categoriaId = null)
    {
        var query = _context.Produtos
       .AsNoTracking()
       .Include(p => p.Categoria)
       .Include(p => p.ModoEntrega)
       .Where(p => p.Estado == EstadoProduto.Activo)
       .Where(p => p.Disponivel)
       .Where(p => !p.ApenasListagem); 

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        var produtos = await query
            .OrderBy(p => p.Categoria!.Nome)
            .ThenBy(p => p.Nome)
            .ToListAsync();

        return Ok(produtos.Select(MapToDto));
    }

    [HttpGet("cliente/listagens")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetListagensCliente([FromQuery] int? categoriaId = null)
    {
        var query = _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .Where(p => p.Estado == EstadoProduto.Activo)
            .Where(p => p.Disponivel)
            .Where(p => p.ApenasListagem);

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        var listagens = await query
            .OrderBy(p => p.Categoria!.Nome)
            .ThenBy(p => p.Nome)
            .ToListAsync();

        return Ok(listagens.Select(MapToDto));
    }

    [HttpGet("meus")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosFornecedor()
    {
        var fornecedorId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(fornecedorId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentFornecedorIsActiveAsync(fornecedorId))
            return StatusCode(StatusCodes.Status403Forbidden, "Conta pendente de validação. Não é possível gerir produtos.");

        var produtos = await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .Where(p => p.FornecedorId == fornecedorId)
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        return Ok(produtos.Select(MapToDto));
    }

    [HttpGet("{idProduto:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProdutoDTO>> GetById(int idProduto)
    {
        var produto = await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .FirstOrDefaultAsync(p => p.Id == idProduto);

        if (produto is null)
            return NotFound($"O Produto com o id {idProduto} não foi encontrado");

        return Ok(MapToDto(produto));
    }

    [HttpPost]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<ProdutoDTO>> Create([FromBody] ProdutoDTO dto)
    {
        var fornecedorId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(fornecedorId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentFornecedorIsActiveAsync(fornecedorId))
            return StatusCode(StatusCodes.Status403Forbidden, "Conta pendente de validação. Não é possível inserir produtos.");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return BadRequest("Nome é obrigatório.");

        var categoriaId = dto.Categoria?.Id ?? dto.CategoriaId;
        if (categoriaId <= 0)
            return BadRequest("Categoria é obrigatória.");

        var modoEntregaId = dto.ModoEntrega?.Id ?? dto.ModoEntregaId;

        var produto = new Produto
        {
            Nome = dto.Nome,
            Detalhe = dto.Detalhe,
            Origem = dto.Origem,
            UrlImagem = dto.UrlImagem,
            Imagem = dto.Imagem,

            ApenasListagem = dto.ApenasListagem,
            ParaAluguer = dto.ApenasListagem ? false : dto.ParaAluguer,

            PrecoBase = dto.ApenasListagem ? 0m : (dto.Preco ?? 0m),
            EmStock = dto.ApenasListagem ? 0m : dto.QtdEmStock,
            Disponivel = dto.ApenasListagem ? true : dto.Disponivel,

            CategoriaId = categoriaId,

            ModoEntregaId = dto.ApenasListagem ? null : modoEntregaId,

            FornecedorId = fornecedorId,

            MaisVendido = dto.ApenasListagem ? false : dto.MaisVendido,
            Promocao = dto.ApenasListagem ? false : dto.Promocao,

            Estado = EstadoProduto.Inactivo,
            PercentagemPlataforma = null
        };

        if (!produto.ApenasListagem && produto.EmStock <= 0)
            produto.Disponivel = false;

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        var created = await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .FirstAsync(p => p.Id == produto.Id);

        return CreatedAtAction(nameof(GetById), new { idProduto = created.Id }, MapToDto(created));
    }

    [HttpPut("{idProduto:int}")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<ProdutoDTO>> Edit(int idProduto, [FromBody] ProdutoDTO dto)
    {
        var fornecedorId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(fornecedorId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentFornecedorIsActiveAsync(fornecedorId))
            return StatusCode(StatusCodes.Status403Forbidden, "Conta pendente de validação. Não é possível editar produtos.");

        var produtoDb = await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .FirstOrDefaultAsync(p => p.Id == idProduto && p.FornecedorId == fornecedorId);

        if (produtoDb is null)
            return NotFound("Produto não encontrado ou não pertence ao fornecedor.");

        produtoDb.Nome = dto.Nome;
        produtoDb.Detalhe = dto.Detalhe;
        produtoDb.Origem = dto.Origem;
        produtoDb.UrlImagem = dto.UrlImagem;
        produtoDb.Imagem = dto.Imagem;

        var categoriaId = dto.Categoria?.Id ?? dto.CategoriaId;
        if (categoriaId > 0)
            produtoDb.CategoriaId = categoriaId;

        produtoDb.ApenasListagem = dto.ApenasListagem;

        if (produtoDb.ApenasListagem)
        {
            produtoDb.ParaAluguer = false;
            produtoDb.PrecoBase = 0m;
            produtoDb.EmStock = 0m;
            produtoDb.Disponivel = true;
            produtoDb.MaisVendido = false;
            produtoDb.Promocao = false;
            produtoDb.ModoEntregaId = null;
        }
        else
        {
            produtoDb.PrecoBase = dto.Preco ?? produtoDb.PrecoBase;
            produtoDb.EmStock = dto.QtdEmStock;
            produtoDb.Disponivel = dto.Disponivel;

            var modoEntregaId = dto.ModoEntrega?.Id ?? dto.ModoEntregaId;
            produtoDb.ModoEntregaId = modoEntregaId;

            produtoDb.MaisVendido = dto.MaisVendido;
            produtoDb.Promocao = dto.Promocao;

            if (produtoDb.EmStock <= 0)
                produtoDb.Disponivel = false;
        }
        produtoDb.ParaAluguer = produtoDb.ApenasListagem ? false : dto.ParaAluguer;

        await _context.SaveChangesAsync();

        var updated = await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.ModoEntrega)
            .FirstAsync(p => p.Id == idProduto);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{idProduto:int}")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> Delete(int idProduto)
    {
        var fornecedorId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(fornecedorId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!await CurrentFornecedorIsActiveAsync(fornecedorId))
            return StatusCode(StatusCodes.Status403Forbidden, "Conta pendente de validação. Não é possível remover produtos.");

        var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == idProduto && p.FornecedorId == fornecedorId);
        if (produto is null)
            return NotFound("Produto não encontrado ou não pertence ao fornecedor.");

        var existeEmEncomendas = await _context.EncomendaItems.AnyAsync(i => i.ProdutoId == idProduto);
        if (existeEmEncomendas)
            return BadRequest("Não é possível remover um produto que já foi encomendado.");

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return Ok(true);
    }
}
