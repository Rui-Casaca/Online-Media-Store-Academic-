namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class TokenDTO
{
    [JsonPropertyName("accesstoken")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("tokentype")]
    public string? TokenType { get; set; }

    [JsonPropertyName("utilizadorid")]
    public string? UtilizadorId { get; set; }

    [JsonPropertyName("utilizadornome")]
    public string? UtilizadorNome { get; set; }

    [JsonPropertyName("utilizadortipo")]
    public string? UtilizadorTipo { get; set; }
}
