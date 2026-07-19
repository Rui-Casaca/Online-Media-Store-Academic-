namespace MyMedia.Api.Repositories.Interfaces;

public interface IEncomendaRepository
{
    Task<List<Encomenda>> ObterEncomendasDoClienteAsync(string clienteId, CancellationToken ct = default);

    Task<int> CriarEncomendaAsync(string clienteId, EncomendaDTO pedido, CancellationToken ct = default);

    Task<bool> PagarAsync(string clienteId, int encomendaId, CancellationToken ct = default);
    Task<bool> CancelarAsync(string clienteId, int encomendaId, CancellationToken ct = default);
}
