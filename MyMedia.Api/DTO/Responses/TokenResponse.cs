namespace MyMedia.Api.DTO.Responses;

public class TokenResponse
{
    [JsonPropertyName("accesstoken")]
    public string AccessToken { get; set; } = default!;

    [JsonPropertyName("tokentype")]
    public string TokenType { get; set; } = "Bearer";

    [JsonPropertyName("utilizadorid")]
    public string UtilizadorId { get; set; } = default!;

    [JsonPropertyName("utilizadornome")]
    public string UtilizadorNome { get; set; } = default!;
}
