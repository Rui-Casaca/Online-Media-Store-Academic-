namespace MyMedia.Rcl.ApiClient.DTO.Shared
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int? CategoriaPaiId { get; set; }
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; }
    }
}
