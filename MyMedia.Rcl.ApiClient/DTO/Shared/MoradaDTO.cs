namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class MoradaDTO
{
    [Required, StringLength(100)]
    public string? Rua { get; set; }

    [Required, StringLength(100)]
    public string? Localidade1 { get; set; }

    [Required]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string? CodigoPostal { get; set; }

    [Required, StringLength(100)]
    public string? Cidade { get; set; }

    [Required, StringLength(100)]
    public string? Pais { get; set; }
}
