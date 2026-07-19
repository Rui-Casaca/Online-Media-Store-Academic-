using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MyMedia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string AccessCookieName = "MyMedia.AccessToken";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    private CookieOptions BuildAccessCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddHours(8)
        };
    }

    private TokenResponse BuildToken(ApplicationUser user)
    {
        var jwtKey = _configuration["JWT:Key"] ?? throw new InvalidOperationException("JWT:Key not configured");
        var issuer = _configuration["JWT:Issuer"];
        var audience = _configuration["JWT:Audience"];

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new("nameid", user.Id),
            new(ClaimTypes.Role, user.Tipo.ToString())
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        var displayName = user.Nome ?? user.UserName ?? user.Email ?? user.Id;
        claims.Add(new Claim(ClaimTypes.Name, displayName));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenResponse
        {
            AccessToken = jwt,
            TokenType = "Bearer",
            UtilizadorId = user.Id,
            UtilizadorNome = displayName
        };
    }

    private static void ValidateRegister(RegisterRequest request)
    {
        if (request.Tipo == UserType.Cliente)
        {
            if (string.IsNullOrWhiteSpace(request.Nome) || string.IsNullOrWhiteSpace(request.Apelido))
                throw new ArgumentException("Para Cliente, Nome e Apelido são obrigatórios.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.NomeEmpresa) && string.IsNullOrWhiteSpace(request.Nome))
                throw new ArgumentException("Para Fornecedor, NomeEmpresa é obrigatório.");
        }
    }

    private static ApplicationUser MapToUser(RegisterRequest request)
    {
        return new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            Tipo = request.Tipo,
            EmailConfirmed = false,

            Nome = request.NomeEmpresa ?? request.Nome,
            Apelido = request.Apelido,
            Telemovel = request.Telemovel,
            NIF = request.NIF,
            Rua = request.Rua,
            Localidade1 = request.Localidade1,
            Cidade = request.Cidade,
            Pais = request.Pais,
            CodigoPostal = request.CodigoPostal,

            Estado = EstadoUtilizador.Pendente,
            DataRegisto = DateTime.Now
        };
    }

    private async Task EnsureRoleExistsAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            var create = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (!create.Succeeded)
            {
                var msg = string.Join("; ", create.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Falha a criar role '{roleName}': {msg}");
            }
        }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            ValidateRegister(request);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

        var user = MapToUser(request);

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var roleName = request.Tipo == UserType.Cliente
            ? Roles.Cliente
            : Roles.Fornecedor;

        try
        {
            await EnsureRoleExistsAsync(roleName);

            var addToRole = await _userManager.AddToRoleAsync(user, roleName);
            if (!addToRole.Succeeded)
                return BadRequest(addToRole.Errors);
        }
        catch (Exception ex)
        {
            return BadRequest($"Utilizador criado mas falhou atribuição do role: {ex.Message}");
        }

        return Ok(true);
    }

    [HttpPost("register-cliente")]
    [AllowAnonymous]
    public Task<IActionResult> RegisterCliente([FromBody] RegisterRequest request)
    {
        request.Tipo = UserType.Cliente;
        return Register(request);
    }

    [HttpPost("register-fornecedor")]
    [AllowAnonymous]
    public Task<IActionResult> RegisterFornecedor([FromBody] RegisterRequest request)
    {
        request.Tipo = UserType.Fornecedor;
        return Register(request);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Unauthorized("Credenciais inválidas.");

        var ok = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!ok)
            return Unauthorized("Credenciais inválidas.");

        if (user.Tipo == UserType.Fornecedor)
            return Unauthorized("Esta conta é de fornecedor. Use o login de fornecedor.");

        if (user.Tipo == UserType.Cliente &&
            !string.Equals(user.Estado, EstadoUtilizador.Activo, StringComparison.OrdinalIgnoreCase))
            return Unauthorized("Conta não está activa.");

        var token = BuildToken(user);

        Response.Cookies.Append(AccessCookieName, token.AccessToken, BuildAccessCookieOptions());

        return Ok(token);
    }

    [HttpPost("login-fornecedor")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> LoginFornecedor([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Unauthorized("Credenciais inválidas.");

        if (user.Tipo != UserType.Fornecedor)
            return Unauthorized("Esta conta não é de fornecedor.");

        var ok = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!ok)
            return Unauthorized("Credenciais inválidas.");

        if (!string.Equals(user.Estado, EstadoUtilizador.Activo, StringComparison.OrdinalIgnoreCase))
            return Unauthorized("Conta não está activa.");

        var token = BuildToken(user);

        Response.Cookies.Append(AccessCookieName, token.AccessToken, BuildAccessCookieOptions());

        return Ok(token);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AccessCookieName, new CookieOptions { Path = "/" });
        return Ok(true);
    }
}
