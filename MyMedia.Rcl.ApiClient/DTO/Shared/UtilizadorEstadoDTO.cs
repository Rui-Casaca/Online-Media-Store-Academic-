namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public sealed class UtilizadorEstadoDTO
{
    [JsonPropertyName("isActive")]
    public bool? IsActiveApi { get; set; }

    [JsonPropertyName("estado")]
    public string? Estado { get; set; }

    [JsonPropertyName("mensagem")]
    public string? Mensagem { get; set; }

    [JsonIgnore]
    public bool IsActive =>
        IsActiveApi ?? 
            string.Equals(Estado, "Activo", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Estado, "Ativo", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Estado, "Active", StringComparison.OrdinalIgnoreCase)
        ;
}
