namespace MyMedia.Rcl.ApiClient.DTO.Shared;

public class ItemCarrinhoDTO
{
    public int ProdutoId { get; set; }
    public string ClienteId { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
}
