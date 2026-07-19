namespace MyMedia.Rcl.ApiClient.Services.Sessao;

public interface IUserSessionService
{
    event Action? AuthStateChanged;

    Task Login(TokenDTO token);
    Task<TokenDTO?> GetToken();
    Task Logout();

    Task<bool> IsUserLoggedIn();
    Task<bool> IsFornecedorAsync();
}
