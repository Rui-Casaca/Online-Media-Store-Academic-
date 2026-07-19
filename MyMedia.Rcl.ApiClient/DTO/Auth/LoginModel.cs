namespace MyMedia.Rcl.ApiClient.DTO.Auth;

public sealed class LoginModel
{
    [Required]
    [EmailAddress]
    [JsonPropertyName("email")]
    public string email { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("password")]
    public string password { get; set; } = string.Empty;
}
