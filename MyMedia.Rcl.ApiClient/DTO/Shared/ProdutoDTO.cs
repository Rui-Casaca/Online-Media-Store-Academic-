namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class ProdutoDTO
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string? Nome { get; set; }

    [Required, StringLength(200)]
    public string? Detalhe { get; set; }

    [StringLength(200)]
    public string? UrlImagem { get; set; }

    public byte[]? Imagem { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O Preço não pode ser negativo")]
    public decimal? Preco { get; set; }

    public bool Promocao { get; set; }
    public bool MaisVendido { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "A Quantidade em Stock não pode ser negativa.")]
    public decimal QtdEmStock { get; set; }

    public bool Disponivel { get; set; }

    [StringLength(100)]
    public string? Origem { get; set; }

    public int CategoriaId { get; set; }
    public CategoriaDTO? categoria { get; set; }

    public int? ModoEntregaId { get; set; }
    public ModoEntregaDTO? modoEntrega { get; set; }

    [JsonIgnore]
    public bool Favorito { get; set; }

    [JsonIgnore]
    public decimal QtdNoCarrinho { get; set; }
    public string? Estado { get; set; }
    public decimal? PercentagemPlataforma { get; set; }
    public bool ApenasListagem { get; set; }
    public bool ParaAluguer { get; set; }
}
