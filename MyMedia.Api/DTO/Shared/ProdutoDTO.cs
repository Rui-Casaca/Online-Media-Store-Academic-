namespace MyMedia.Api.DTO.Shared;

public sealed class ProdutoDTO
{
    public int Id { get; set; }

    public string? Nome { get; set; }
    public string? Detalhe { get; set; }
    public string? UrlImagem { get; set; }
    public byte[]? Imagem { get; set; }

    public decimal? Preco { get; set; }

    public bool Promocao { get; set; }
    public bool MaisVendido { get; set; }

    public decimal QtdEmStock { get; set; }
    public bool Disponivel { get; set; }
    public string? Origem { get; set; }

    public int CategoriaId { get; set; }
    public int? ModoEntregaId { get; set; }

    [JsonPropertyName("categoria")]
    public CategoriaDTO? Categoria { get; set; }

    [JsonPropertyName("modoEntrega")]
    public ModoEntregaDTO? ModoEntrega { get; set; }

    public string? Estado { get; set; }
    public decimal? PercentagemPlataforma { get; set; }

    [JsonIgnore]
    public bool Favorito { get; set; }

    [JsonIgnore]
    public decimal QtdNoCarrinho { get; set; }

    public bool ApenasListagem { get; set; }

    public bool ParaAluguer { get; set; }
}
