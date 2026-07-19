namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class EncomendaDTO
{
    public List<EncomendaItemDTO> Itens { get; set; } = new();
    public MoradaDTO Morada { get; set; } = new();
}
