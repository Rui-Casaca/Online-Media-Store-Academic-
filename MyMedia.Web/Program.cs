using Blazored.LocalStorage;
using MyMedia.Web.Components;
using MyMedia.Rcl.Products.Services.Interfaces;
using MyMedia.Rcl.Products.Services;
using MyMedia.Rcl.ApiClient.Services.Core;
using MyMedia.Rcl.ApiClient.Services.Carrinho;
using MyMedia.Rcl.ApiClient.Services.Favoritos;
using MyMedia.Rcl.ApiClient.Services.Sessao;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7145/");
});

builder.Services.AddScoped<ISliderUtilsServices, SliderUtilsServices>();
builder.Services.AddScoped<ICardsUtilsServices, CardsUtilsServices>();

builder.Services.AddScoped<IUserSessionService, UserSessionService>();
builder.Services.AddScoped<IFavoritosTemporariosServices, FavoritosTemporariosService>();
builder.Services.AddScoped<ICarrinhosComprasTemporarioServices, CarrinhoComprasTemporarioService>();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapGet("/favicon.ico", (HttpContext ctx) =>
{
    ctx.Response.Redirect("/_content/MyMedia.Rcl.Common/img/MyMEDIA_favicon.png");
    return Task.CompletedTask;
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(MyMedia.Rcl.Common.AssemblyMarker).Assembly,
        typeof(MyMedia.Rcl.Products.AssemblyMarker).Assembly
    );

app.Run();
