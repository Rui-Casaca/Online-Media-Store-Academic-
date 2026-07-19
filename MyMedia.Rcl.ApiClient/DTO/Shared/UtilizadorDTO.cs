namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class UtilizadorDTO
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string? Nome { get; set; }

    [Required, StringLength(100)]
    public string? Apelido { get; set; }

    [Required, StringLength(100)]
    public string? Rua { get; set; }

    [Required, StringLength(100)]
    public string? Localidade1 { get; set; }

    [StringLength(100)]
    public string? Localidade2 { get; set; }

    [Required, StringLength(100)]
    public string? Pais { get; set; }

    public string Estado { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string? Cidade { get; set; }

    public DateTime DataRegisto { get; set; }

    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string? Telemovel { get; set; }

    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string? CodigoPostal { get; set; }

    [ValidarNif(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }
}
