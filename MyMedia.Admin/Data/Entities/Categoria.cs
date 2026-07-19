namespace MyMedia.Admin.Data.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome da categoria é obrigatório!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Só podem ser números positivos!")]
        public int Ordem { get; set; } = 0;

        [StringLength(200)]
        public string? UrlImagem { get; set; }

        public byte[]? Imagem { get; set; }

        public bool Status { get; set; } = true;

        public int? CategoriaPaiId { get; set; }

        [JsonIgnore]
        public Categoria? CategoriaPai { get; set; }

        [JsonIgnore]
        public ICollection<Categoria> Subcategorias { get; set; } = new List<Categoria>();

        [JsonIgnore]
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();

        [NotMapped]
        public int ProductCount => Produtos?.Count ?? 0;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
