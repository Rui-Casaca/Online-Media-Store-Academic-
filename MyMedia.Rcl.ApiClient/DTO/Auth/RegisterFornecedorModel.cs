namespace MyMedia.Rcl.ApiClient.DTO.Auth;

public sealed class RegisterFornecedorModel
{
    [Required(ErrorMessage = "Nome empresarial é obrigatório.")]
    [StringLength(150)]
    public string NomeEmpresa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Representante é obrigatório.")]
    [StringLength(120)]
    public string Representante { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password é obrigatória.")]
    [MinLength(6, ErrorMessage = "Password deve ter pelo menos 6 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [JsonIgnore]
    [Compare(nameof(Password), ErrorMessage = "As passwords não coincidem.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [ValidarNif]
    public long? NIF { get; set; }

    [Required(ErrorMessage = "Telemóvel é obrigatório.")]
    [Phone(ErrorMessage = "Telemóvel inválido.")]
    [StringLength(30)]
    public string Telemovel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rua/Morada é obrigatória.")]
    [StringLength(200)]
    public string Rua { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Localidade1 { get; set; }

    [StringLength(120)]
    public string? Localidade2 { get; set; }

    [Required(ErrorMessage = "Cidade é obrigatória.")]
    [StringLength(120)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "País é obrigatório.")]
    [StringLength(80)]
    public string Pais { get; set; } = "Portugal";

    [Required(ErrorMessage = "Código Postal é obrigatório.")]
    [StringLength(20)]
    public string CodigoPostal { get; set; } = string.Empty;

    [JsonIgnore]
    public string Morada
    {
        get => Rua;
        set => Rua = value;
    }
}
