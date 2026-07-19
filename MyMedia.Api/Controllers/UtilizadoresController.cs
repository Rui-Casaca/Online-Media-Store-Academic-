namespace MyMedia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UtilizadoresController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UtilizadoresController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("nameid") ??
        User.FindFirstValue("sub");

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UtilizadorDTO>> GetMe()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized("Token sem claim de utilizador.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return NotFound("Utilizador não encontrado.");

        var dto = new UtilizadorDTO
        {
            Email = user.Email ?? string.Empty,
            Nome = user.Nome,
            Apelido = user.Apelido,
            Rua = user.Rua,
            Localidade1 = user.Localidade1,
            Localidade2 = user.Localidade2,
            Cidade = user.Cidade,
            CodigoPostal = user.CodigoPostal,
            Pais = user.Pais,
            Telemovel = user.Telemovel,
            NIF = user.NIF,
            Estado = user.Estado,
            DataRegisto = user.DataRegisto
        };

        return Ok(dto);
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<IActionResult> UpdateMe([FromBody] UtilizadorDTO dto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized("Token sem claim de utilizador.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return NotFound("Utilizador não encontrado.");

        if (!string.IsNullOrWhiteSpace(dto.Email) && !string.Equals(dto.Email, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            user.Email = dto.Email;
            user.UserName = dto.Email; 
        }

        user.Nome = dto.Nome;
        user.Apelido = dto.Apelido;
        user.Rua = dto.Rua;
        user.Localidade1 = dto.Localidade1;
        user.Localidade2 = dto.Localidade2;
        user.Cidade = dto.Cidade;
        user.CodigoPostal = dto.CodigoPostal;
        user.Pais = dto.Pais;
        user.Telemovel = dto.Telemovel;
        user.NIF = dto.NIF;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(true);
    }

    [HttpGet("{utilizadorId}/estado")]
    [Authorize]
    public async Task<ActionResult<UtilizadorEstadoDTO>> GetEstado(string utilizadorId)
    {
        var currentId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentId))
            return Unauthorized("Token sem claim de utilizador.");

        if (!string.Equals(currentId, utilizadorId, StringComparison.Ordinal))
            return Forbid();

        var user = await _userManager.FindByIdAsync(utilizadorId);
        if (user is null)
            return NotFound("Utilizador não encontrado.");

        var isActive = string.Equals(user.Estado, EstadoUtilizador.Activo, StringComparison.OrdinalIgnoreCase);
        var mensagem = isActive
            ? "Utilizador activo."
            : string.Equals(user.Estado, EstadoUtilizador.Pendente, StringComparison.OrdinalIgnoreCase)
                ? "Conta pendente de validação."
                : "Conta inactiva.";

        return Ok(new UtilizadorEstadoDTO { IsActive = isActive, Mensagem = mensagem });
    }
}
