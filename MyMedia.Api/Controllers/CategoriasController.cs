namespace MyMedia.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategorias()
    {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Ordem)      
            .ThenBy(c => c.Nome)
            .Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nome = c.Nome ?? string.Empty,
                CategoriaPaiId = c.CategoriaPaiId,

                UrlImagem = c.UrlImagem,
                Imagem = c.Imagem
            })
            .ToListAsync();

        return Ok(categorias);
    }

}
