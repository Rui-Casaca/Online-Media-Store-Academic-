namespace MyMedia.Rcl.Common.Data;
public sealed class RegisterUserFormModel
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Apelido é obrigatório")]
    public string Apelido { get; set; } = "";

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password é obrigatória")]
    [MinLength(6, ErrorMessage = "Password deve ter no mínimo 6 caracteres")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Confirmar password é obrigatório")]
    [Compare(nameof(Password), ErrorMessage = "Passwords não coincidem")]
    public string ConfirmPassword { get; set; } = "";

    [Range(100000000, 999999999, ErrorMessage = "NIF inválido")]
    public int NIF { get; set; }

    public string Telemovel { get; set; } = "";
    public string Rua { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string Cidade { get; set; } = "";
    public string Pais { get; set; } = "";
}
