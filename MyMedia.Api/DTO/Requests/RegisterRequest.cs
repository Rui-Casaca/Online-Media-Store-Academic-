namespace MyMedia.Api.DTO.Requests;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;

    [Required]
    public string Password { get; set; } = default!;

    [Required]
    public UserType Tipo { get; set; } = UserType.Cliente;

    [StringLength(100)]
    public string? Nome { get; set; }

    [StringLength(100)]
    public string? Apelido { get; set; }

    [StringLength(200)]
    public string? NomeEmpresa { get; set; }

    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string? Telemovel { get; set; }

    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    [StringLength(100)]
    public string? Rua { get; set; }

    [StringLength(100)]
    public string? Localidade1 { get; set; }

    [StringLength(100)]
    public string? Cidade { get; set; }

    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string? CodigoPostal { get; set; }

    [StringLength(100)]
    public string? Pais { get; set; }
}
