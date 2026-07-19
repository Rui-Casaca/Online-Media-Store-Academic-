namespace MyMedia.Api.DTO.Shared;

public class EncomendaDTO
{
    public MoradaDTO Morada { get; set; }
    public List<EncomendaItemDTO> Itens { get; set; }
}
