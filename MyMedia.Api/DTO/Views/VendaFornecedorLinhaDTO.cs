namespace MyMedia.Api.DTO.Views;

/// <summary>
/// Linha do histórico de vendas de um fornecedor.
/// Cada linha corresponde a um item de encomenda (produto) vendido.
/// </summary>
public sealed class VendaFornecedorLinhaDTO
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
