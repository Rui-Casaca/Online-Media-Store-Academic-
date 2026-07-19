namespace MyMedia.Admin.Data.Domain.Entities
{
    public class CarrinhoCompras
    {
        public int Id { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "A Quantidade não pode ser negativa.")]
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantidade { get; set; }

        public int ProdutoId { get; set; }

        [JsonIgnore]
        public Produto Produto { get; set; } = null!;

        [Required]
        public string ClienteId { get; set; } = null!;
    }
}
