namespace MyMedia.Rcl.ApiClient.DTO.Views;
public sealed class VendaFornecedorLinhaViewDTO
{
    public int EncomendaId { get; set; }
    public DateTime Data { get; set; }

    public EstadoEncomenda Estado { get; set; }

    public bool PagamentoEfetuado { get; set; }
    public bool PagamentoConfirmadoInternamente { get; set; }

    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = string.Empty;
    public string? NomeCategoria { get; set; }

    public decimal Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal TotalLinha { get; set; }
}
