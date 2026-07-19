namespace MyMedia.Api.DTO.Requests;

public sealed class AtualizarQuantidadeRequest
{
    [JsonPropertyName("novaQuantidade")]
    public decimal? NovaQuantidade { get; set; }

    [JsonPropertyName("quantidade")]
    public decimal? Quantidade { get; set; }
}
