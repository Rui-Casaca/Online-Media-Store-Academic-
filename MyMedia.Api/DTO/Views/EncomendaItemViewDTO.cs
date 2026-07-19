namespace MyMedia.Api.DTO.Views;

public sealed class EncomendaItemViewDTO
{
    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = string.Empty;
    public string? DetalheProduto { get; set; }
    public string? NomeCategoria { get; set; }

    public decimal Quantidade { get; set; }
    public decimal Preco { get; set; }

    public string? ModoEntrega { get; set; }
}
