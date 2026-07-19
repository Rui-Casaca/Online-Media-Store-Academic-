namespace MyMedia.Rcl.ApiClient.DTO.Views;

public sealed class EncomendaItemViewDTO
{
    public int Id { get; set; }

    public decimal Quantidade { get; set; }

    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = string.Empty;
    public string DetalheProduto { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public string NomeCategoria { get; set; } = string.Empty;

    public string ModoEntrega { get; set; } = string.Empty;
    public string? DetalheModoEntrega { get; set; }
}
