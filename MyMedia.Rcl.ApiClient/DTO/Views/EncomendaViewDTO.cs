namespace MyMedia.Rcl.ApiClient.DTO.Views;

public sealed class EncomendaViewDTO
{
    public int Id { get; set; }
    public DateTime Data { get; set; }

    public EstadoEncomenda Estado { get; set; }

    public bool PagamentoEfetuado { get; set; }
    public bool PagamentoConfirmadoInternamente { get; set; }

    public int? ModoEntregaId { get; set; }
    public ModoEntregaDTO? ModoEntrega { get; set; }

    public string Rua { get; set; } = string.Empty;
    public string Localidade1 { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;

    public List<EncomendaItemViewDTO> ProdutosEncomendados { get; set; } = new();
}
