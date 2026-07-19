using System;
using System.Net.Http;
using System.Security.Claims;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyMedia.Rcl.ApiClient.Services.Carrinho;
using MyMedia.Rcl.ApiClient.Services.Core;
using MyMedia.Rcl.ApiClient.Services.Favoritos;
using MyMedia.Rcl.ApiClient.Services.Sessao;
using MyMedia.Rcl.Products.Services;
using MyMedia.Rcl.Products.Services.Interfaces;

namespace MyMedia.Hybrid;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        builder.Services.AddBlazoredLocalStorage();

        builder.Services.AddAuthorizationCore();
        builder.Services.AddScoped<AuthenticationStateProvider, HybridAuthenticationStateProvider>();

        builder.Services.AddTransient<ISliderUtilsServices, SliderUtilsServices>();
        builder.Services.AddTransient<ICardsUtilsServices, CardsUtilsServices>();

        // Base address da API:
        // ANDROID (emulador): 10.0.2.2 aponta para o localhost do PC.
        // Nota: HTTPS no Android costuma falhar por certificado dev -> em DEBUG ignoramos a validação do certificado.
        var apiBaseAddress =
#if ANDROID
            "https://10.0.2.2:7145";
#else
            "https://localhost:7145";
#endif

        builder.Services.AddScoped(_ =>
        {
#if ANDROID && DEBUG
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            return new HttpClient(handler)
            {
                BaseAddress = new Uri(apiBaseAddress)
            };
#else
            return new HttpClient
            {
                BaseAddress = new Uri(apiBaseAddress)
            };
#endif
        });

        builder.Services.AddScoped<IApiService, ApiService>();

        builder.Services.AddScoped<IUserSessionService, UserSessionService>();
        builder.Services.AddScoped<IFavoritosTemporariosServices, FavoritosTemporariosService>();
        builder.Services.AddScoped<ICarrinhosComprasTemporarioServices, CarrinhoComprasTemporarioService>();

        return builder.Build();
    }

    private sealed class HybridAuthenticationStateProvider : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
            return Task.FromResult(new AuthenticationState(anonymous));
        }
    }
}
