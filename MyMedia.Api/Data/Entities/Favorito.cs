namespace MyMedia.Api.Data.Entities
{
    public class Favorito
    {
        public int Id { get; set; }

        [Required]
        public string ClienteId { get; set; } = null!;

        [Required]
        public int ProdutoId { get; set; }

        [JsonIgnore]
        public Produto Produto { get; set; } = null!;
    }
}
