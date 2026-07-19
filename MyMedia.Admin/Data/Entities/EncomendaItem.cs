namespace MyMedia.Admin.Data.Domain.Entities
{
    public class EncomendaItem
    {
        public int Id { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "A Quantidade Encomendada não pode ser negativa.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantidade { get; set; }

        public int EncomendaId { get; set; }

        [JsonIgnore]
        public Encomenda Encomenda { get; set; } = null!;

        public int ProdutoId { get; set; }

        [JsonIgnore]
        public Produto Produto { get; set; } = null!;

        [StringLength(100)]
        public string NomeProduto { get; set; } = string.Empty;

        [StringLength(100)]
        public string DetalheProduto { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "O Preço não pode ser negativo.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "O Preço Unitário não pode ser negativo.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoUnitario { get; set; }

        [StringLength(100)]
        public string ModoEntrega { get; set; } = string.Empty;

        [StringLength(100)]
        public string? DetalheModoEntrega { get; set; }

        [StringLength(100)]
        public string NomeCategoria { get; set; } = string.Empty;
    }
}
