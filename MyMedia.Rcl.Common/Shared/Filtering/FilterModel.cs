namespace MyMedia.Rcl.Common.Shared.Filtering;

public class FilterModel
{
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;

    public string ModoEntrega { get; set; } = string.Empty;

    public string Disponivel { get; set; } = string.Empty;

    public string EstadoEncomenda { get; set; } = string.Empty; 
    public string Pagas { get; set; } = string.Empty;           

    public DateTime? DataInicial { get; set; }
    public DateTime? DataFinal { get; set; }

    public string Produto { get; set; } = string.Empty;
    public bool IncluirNaoPagas { get; set; }
    public bool IncluirCanceladas { get; set; }

    public void ClearAll()
    {
        Nome = string.Empty;
        Categoria = string.Empty;
        ModoEntrega = string.Empty;
        Disponivel = string.Empty;

        EstadoEncomenda = string.Empty;
        Pagas = string.Empty;
        DataInicial = null;
        DataFinal = null;

        Produto = string.Empty;
        IncluirNaoPagas = false;
        IncluirCanceladas = false;
    }
}
