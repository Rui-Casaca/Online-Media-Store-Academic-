namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Cliente")]
public class FavoritosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public FavoritosController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("nameid") ??
        User.FindFirstValue("sub");

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Favorito>>> GetFavoritos()
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var favoritos = await _context.Favoritos
            .AsNoTracking()
            .Where(f => f.ClienteId == clienteId)
            .ToListAsync();

        return Ok(favoritos);
    }

    [HttpPost("{produtoId:int}")]
    public async Task<IActionResult> AdicionarFavorito([FromRoute] int produtoId)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var produtoExiste = await _context.Produtos.AsNoTracking().AnyAsync(p => p.Id == produtoId);
        if (!produtoExiste)
            return NotFound("Produto não encontrado.");

        var existe = await _context.Favoritos.AnyAsync(f => f.ClienteId == clienteId && f.ProdutoId == produtoId);
        if (existe)
            return Ok(true);

        _context.Favoritos.Add(new Favorito
        {
            ClienteId = clienteId,
            ProdutoId = produtoId
        });

        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpDelete("{produtoId:int}")]
    public async Task<IActionResult> RemoverFavorito([FromRoute] int produtoId)
    {
        var clienteId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(clienteId))
            return Unauthorized("Token sem claim de utilizador.");

        var favorito = await _context.Favoritos
            .FirstOrDefaultAsync(f => f.ClienteId == clienteId && f.ProdutoId == produtoId);

        if (favorito is null)
            return NotFound("Produto não existe nos favoritos.");

        _context.Favoritos.Remove(favorito);
        await _context.SaveChangesAsync();

        return Ok(true);
    }
}
