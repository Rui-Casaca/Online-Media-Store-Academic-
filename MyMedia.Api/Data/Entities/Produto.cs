namespace MyMedia.Api.Data.Entities
{
    public class Produto
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Nome { get; set; }

        [Required, StringLength(200)]
        public string Detalhe { get; set; } = "";

        [StringLength(100)]
        public string? Origem { get; set; }

        [StringLength(200)]
        public string? UrlImagem { get; set; }

        public byte[]? Imagem { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "O Preço Base não pode ser negativo.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoBase { get; set; }

        [Range(0, 100, ErrorMessage = "A percentagem deve estar entre 0 e 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? PercentagemPlataforma { get; set; }

        [NotMapped]
        public decimal PrecoFinal
        {
            get
            {
                var percent = PercentagemPlataforma ?? 0m;
                return Math.Round(PrecoBase * (1m + percent / 100m), 2, MidpointRounding.AwayFromZero);
            }
        }

        public EstadoProduto Estado { get; set; } = EstadoProduto.Pendente;

        public bool Promocao { get; set; }
        public bool MaisVendido { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "A Quantidade em Stock não pode ser negativa.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal EmStock { get; set; }

        public bool Disponivel { get; set; } = true;

        public int CategoriaId { get; set; }
        [JsonIgnore]
        public Categoria? Categoria { get; set; }

        public int? ModoEntregaId { get; set; }
        [JsonIgnore]
        public ModoEntrega? ModoEntrega { get; set; }

        [Required]
        public string FornecedorId { get; set; } = null!;

        [JsonIgnore]
        public ApplicationUser? Fornecedor { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public bool ParaAluguer { get; set; } = false;

        public bool ApenasListagem { get; set; } = false;
    }
}
