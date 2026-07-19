namespace MyMedia.Rcl.ApiClient.Services.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddMyMediaApiClient(this IServiceCollection services, string? baseUrl = null)
    {
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(baseUrl, UriKind.Absolute)
            });
        }

        services.AddScoped<IUserSessionService, UserSessionService>();
        services.AddScoped<IApiService, ApiService>();
        services.AddScoped(sp => sp.GetRequiredService<IApiService>());

        services.AddScoped<IFavoritosTemporariosServices, FavoritosTemporariosService>();
        services.AddScoped<ICarrinhosComprasTemporarioServices, CarrinhoComprasTemporarioService>();

        return services;
    }
}
