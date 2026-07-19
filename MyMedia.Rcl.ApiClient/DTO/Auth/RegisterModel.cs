namespace MyMedia.Rcl.ApiClient.DTO.Auth;

public sealed class RegisterModel
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Apelido { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a password.")]
    [Compare(nameof(Password), ErrorMessage = "As passwords não coincidem.")]
    [JsonIgnore]
    public string ConfirmPassword { get; set; } = string.Empty;

    [ValidarNif]
    public long? NIF { get; set; }

    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string? Telemovel { get; set; }

    [Required, StringLength(100)]
    public string Rua { get; set; } = string.Empty;

    [JsonIgnore]
    public string Localidade
    {
        get => Localidade1;
        set => Localidade1 = value;
    }

    [Required, StringLength(100)]
    [JsonPropertyName("localidade1")]
    public string Localidade1 { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string CodigoPostal { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Pais { get; set; } = string.Empty;
}
