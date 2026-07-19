namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public class ModoEntregaDTO
{
    public int Id { get; set; }

    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    [StringLength(200)]
    public string? Detalhe { get; set; }

    [JsonIgnore]
    public ICollection<ProdutoDTO>? produtos { get; set; }
}
