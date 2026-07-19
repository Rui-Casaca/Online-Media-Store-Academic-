namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public class ProdutoFavorito : IEquatable<ProdutoFavorito>
{
    public int Id { get; set; }
    public string ClienteId { get; set; } = string.Empty;
    public int ProdutoId { get; set; }

    [JsonIgnore]
    public bool Efavorito { get; set; }

    [JsonIgnore]
    public ProdutoDTO? produto { get; set; }

    public bool Equals(ProdutoFavorito? other)
        => other is not null && ProdutoId == other.ProdutoId;

    public override bool Equals(object? obj)
        => obj is ProdutoFavorito other && Equals(other);

    public override int GetHashCode()
        => ProdutoId.GetHashCode();
}
