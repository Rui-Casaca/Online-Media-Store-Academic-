namespace MyMedia.Rcl.ApiClient.Services.Core;

public sealed class ApiService : IApiService
{
    private readonly HttpClient _http;
    private readonly IUserSessionService _userSession;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ApiService(HttpClient http, IUserSessionService userSession)
    {
        _http = http;
        _userSession = userSession;

        if (_http.BaseAddress is null && !string.IsNullOrWhiteSpace(AppConfig.BaseUrl))
            _http.BaseAddress = new Uri(AppConfig.BaseUrl, UriKind.Absolute);
    }

    private async Task ApplyAuthAsync()
    {
        var token = await _userSession.GetToken();

        if (!string.IsNullOrWhiteSpace(token?.AccessToken))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    private static async Task<string?> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
                return response.ReasonPhrase;

            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                        return m.GetString();
                    if (doc.RootElement.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String)
                        return t.GetString();
                }
            }
            catch
            {}

            return body;
        }
        catch
        {
            return response.ReasonPhrase;
        }
    }

    private static async Task<T?> ReadJsonAsync<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
            return default;

        return JsonSerializer.Deserialize<T>(body, JsonOptions);
    }

    private static bool IsRetryableEndpoint(HttpStatusCode statusCode)
     => statusCode == HttpStatusCode.NotFound;

    public async Task<List<ProdutoDTO>?> GetListagensClienteAsync(int? categoriaId = null)
    {
        var qs = categoriaId.HasValue ? $"?categoriaId={categoriaId.Value}" : string.Empty;

        var r = await TryGetAsync<List<ProdutoDTO>>(
            $"api/Produtos/cliente/listagens{qs}",
            $"api/produtos/cliente/listagens{qs}");

        return r.Success ? r.Data : null;
    }
    private async Task<ApiResponse<T>> TryGetAsync<T>(params string[] urls)
    {
        await ApplyAuthAsync();

        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.GetAsync(url);
            }
            catch (Exception ex)
            {
                return ApiResponse<T>.Fail(ex.Message);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                continue;

            if (!response.IsSuccessStatusCode)
                return ApiResponse<T>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            var data = await ReadJsonAsync<T>(response);
            return ApiResponse<T>.Ok(data, (int)response.StatusCode);
        }

        return ApiResponse<T>.Fail("Endpoint não encontrado.", 404);
    }

    private async Task<ApiResponse<bool>> TryDeleteAsync(params string[] urls)
    {
        await ApplyAuthAsync();

        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.DeleteAsync(url);
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Fail(ex.Message);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                continue;

            if (!response.IsSuccessStatusCode)
                return ApiResponse<bool>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            return ApiResponse<bool>.Ok(true, (int)response.StatusCode);
        }

        return ApiResponse<bool>.Fail("Endpoint não encontrado.", 404);
    }

    private async Task<ApiResponse<TOut>> TryPutAsync<TBody, TOut>(TBody body, params string[] urls)
    {
        await ApplyAuthAsync();

        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.PutAsJsonAsync(url, body, JsonOptions);
            }
            catch (Exception ex)
            {
                return ApiResponse<TOut>.Fail(ex.Message);
            }

            if (IsRetryableEndpoint(response.StatusCode))
                continue;

            if (!response.IsSuccessStatusCode)
                return ApiResponse<TOut>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            if (response.StatusCode == HttpStatusCode.NoContent)
                return ApiResponse<TOut>.Ok(default, (int)response.StatusCode);

            var data = await ReadJsonAsync<TOut>(response);
            return ApiResponse<TOut>.Ok(data, (int)response.StatusCode);
        }

        return ApiResponse<TOut>.Fail("Endpoint não encontrado ou payload incompatível.", 404);
    }

    private async Task<ApiResponse<bool>> TryPutAsync<TBody>(TBody body, params string[] urls)
    {
        await ApplyAuthAsync();

        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.PutAsJsonAsync(url, body, JsonOptions);
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Fail(ex.Message);
            }

            if (IsRetryableEndpoint(response.StatusCode))
                continue;

            if (!response.IsSuccessStatusCode)
                return ApiResponse<bool>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            return ApiResponse<bool>.Ok(true, (int)response.StatusCode);
        }

        return ApiResponse<bool>.Fail("Endpoint não encontrado ou payload incompatível.", 404);
    }

    private async Task<ApiResponse<TOut>> TryPostAsync<TBody, TOut>(TBody body, params string[] urls)
    {
        await ApplyAuthAsync();

        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.PostAsJsonAsync(url, body, JsonOptions);
            }
            catch (Exception ex)
            {
                return ApiResponse<TOut>.Fail(ex.Message);
            }

            if (IsRetryableEndpoint(response.StatusCode))
                continue;

            if (!response.IsSuccessStatusCode)
                return ApiResponse<TOut>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            if (response.StatusCode == HttpStatusCode.NoContent)
                return ApiResponse<TOut>.Ok(default, (int)response.StatusCode);

            var data = await ReadJsonAsync<TOut>(response);
            return ApiResponse<TOut>.Ok(data, (int)response.StatusCode);
        }

        return ApiResponse<TOut>.Fail("Endpoint não encontrado ou payload incompatível.", 404);
    }

    private async Task<ApiResponse<bool>> TryPostAsync<TBody>(TBody body, params string[] urls)
    {
        var result = await TryPostAsync<TBody, object?>(body, urls);
        return result.Success ? ApiResponse<bool>.Ok(true, result.StatusCode) : ApiResponse<bool>.Fail(result.ErrorMessage ?? "Erro na API.", result.StatusCode);
    }

    private static string? TryGetJwtClaim(string jwtToken, params string[] claimTypes)
    {
        try
        {
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(jwtToken);
            foreach (var ct in claimTypes)
            {
                var v = jwt.Claims.FirstOrDefault(c => string.Equals(c.Type, ct, StringComparison.OrdinalIgnoreCase))?.Value;
                if (!string.IsNullOrWhiteSpace(v))
                    return v;
            }

            foreach (var ct in claimTypes)
            {
                var v = jwt.Claims.FirstOrDefault(c => c.Type.EndsWith(ct, StringComparison.OrdinalIgnoreCase))?.Value;
                if (!string.IsNullOrWhiteSpace(v))
                    return v;
            }
        }
        catch
        {}

        return null;
    }

    private static TokenDTO ConvertAuthResponse(AuthResponse auth)
    {
        var t = new TokenDTO
        {
            AccessToken = auth.Token,
            TokenType = "Bearer",
            UtilizadorNome = auth.UserName,
            UtilizadorTipo = auth.Tipo
        };

        t.UtilizadorId = TryGetJwtClaim(auth.Token,
            "utilizadorid", "userId", "userid", "nameid", "sub", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

        t.UtilizadorTipo ??= TryGetJwtClaim(auth.Token, "tipo", "Tipo", "role", "roles");

        return t;
    }

    private static async Task<TokenDTO?> ParseTokenAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
            return null;

        try
        {
            var token = JsonSerializer.Deserialize<TokenDTO>(body, JsonOptions);
            if (token is not null && !string.IsNullOrWhiteSpace(token.AccessToken))
            {
                token.UtilizadorTipo ??= TryGetJwtClaim(token.AccessToken, "utilizadortipo", "tipo", "Tipo", "role", "roles");
                return token;
            }
        }
        catch
        {}

        try
        {
            var token = JsonSerializer.Deserialize<TokenDTO>(body, JsonOptions);
            if (token is not null && !string.IsNullOrWhiteSpace(token.AccessToken))
            {
                token.UtilizadorTipo ??= TryGetJwtClaim(token.AccessToken, "utilizadortipo", "tipo", "Tipo", "role", "roles");
                return token;
            }
        }
            catch
            {}

        var trimmed = body.Trim().Trim('"');
        if (trimmed.Count(c => c == '.') == 2)
        {
            return new TokenDTO
            {
                AccessToken = trimmed,
                TokenType = "Bearer",
                UtilizadorId = TryGetJwtClaim(trimmed, "utilizadorid", "userId", "nameid", "sub"),
                UtilizadorTipo = TryGetJwtClaim(trimmed, "tipo", "Tipo", "role", "roles"),
                UtilizadorNome = TryGetJwtClaim(trimmed, "unique_name", "name")
            };
        }

        return null;
    }

    private async Task<ApiResponse<bool>> LoginInternal(LoginModel model, params string[] urls)
    {
        if (string.IsNullOrWhiteSpace(model.email) || string.IsNullOrWhiteSpace(model.password))
            return ApiResponse<bool>.Fail("Email e password são obrigatórios.");

        var payloads = new object[]
        {
            new { model.email, model.password },
            new { userName = model.email, model.password },
            new { UserName = model.email, Password = model.password },
            new { username = model.email, model.password }
        };

        foreach (var url in urls)
        {
            foreach (var payload in payloads)
            {
                _http.DefaultRequestHeaders.Authorization = null;

                HttpResponseMessage response;
                try
                {
                    response = await _http.PostAsJsonAsync(url, payload, JsonOptions);
                }
                catch (Exception ex)
                {
                    return ApiResponse<bool>.Fail(ex.Message);
                }

                if (IsRetryableEndpoint(response.StatusCode))
                    continue;

                if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
                    return ApiResponse<bool>.Fail(await ReadErrorAsync(response) ?? "Credenciais inválidas.", (int)response.StatusCode);

                if (!response.IsSuccessStatusCode)
                    return ApiResponse<bool>.Fail(await ReadErrorAsync(response) ?? "Erro no login.", (int)response.StatusCode);

                var token = await ParseTokenAsync(response);
                if (token is null || string.IsNullOrWhiteSpace(token.AccessToken))
                    return ApiResponse<bool>.Fail("A API devolveu um token inválido.", (int)response.StatusCode);

                await _userSession.Login(token);
                return ApiResponse<bool>.Ok(true, (int)response.StatusCode);
            }
        }

        return ApiResponse<bool>.Fail("Endpoint de login não encontrado ou payload incompatível.", 404);
    }

    public Task<ApiResponse<bool>> Login(LoginModel model)
        => LoginInternal(model,
            "api/Auth/login",
            "api/auth/login",
            "api/Auth/login-cliente",
            "api/Conta/login");

    public Task<ApiResponse<bool>> LoginFornecedor(LoginModel model)
        => LoginInternal(model,
            "api/Auth/login-fornecedor",
            "api/auth/login-fornecedor",
            "api/Auth/login");



    private async Task<ApiResponse<bool>> RegisterInternal(object fullPayload, object legacyPayload, params string[] urls)
    {
        foreach (var url in urls)
        {
            var r1 = await TryPostAsync(fullPayload, url);
            if (r1.Success)
                return r1;

            if (r1.StatusCode == 404)
                continue;

            var r2 = await TryPostAsync(legacyPayload, url);
            if (r2.Success)
                return r2;

            if (r2.StatusCode == 404)
                continue;
        }

        return ApiResponse<bool>.Fail("Endpoint de registo não encontrado ou payload incompatível.", 404);
    }

    public Task<ApiResponse<bool>> RegistarUtilizador(RegisterModel model)
    {
        var legacy = new
        {
            UserName = model.Email,
            model.Email,
            model.Password,
            Tipo = "Cliente"
        };

        return RegisterInternal(model, legacy,
            "api/Auth/register-cliente",
            "api/auth/register-cliente",
            "api/Auth/register",
            "api/auth/register");
    }

    public Task<ApiResponse<bool>> RegistarFornecedor(RegisterFornecedorModel model)
    {
        var legacy = new
        {
            UserName = model.Email,
            model.Email,
            model.Password,
            Tipo = "Fornecedor",

            Nome = model.NomeEmpresa,
            Apelido = model.Representante,
            model.Telemovel,
            model.NIF,
            model.Rua,
            model.Localidade1,
            model.Localidade2,
            model.Cidade,
            model.Pais,
            model.CodigoPostal
        };

        return RegisterInternal(model, legacy,
            "api/Auth/register-fornecedor",
            "api/auth/register-fornecedor",
            "api/Auth/register",
            "api/auth/register");
    }

    public Task<ApiResponse<UtilizadorDTO>> ObterDadosUtilizadorAsync()
        => TryGetAsync<UtilizadorDTO>(
            "api/Utilizadores/me",
            "api/utilizadores/me",
            "api/Users/me",
            "api/users/me");

    public Task<ApiResponse<bool>> EditarDadosUtilizadorAsync(UtilizadorDTO utilizador)
        => TryPutAsync(utilizador,
            "api/Utilizadores/me",
            "api/utilizadores/me",
            "api/Users/me",
            "api/users/me");

    public async Task<ApiResponse<UtilizadorEstadoDTO>> VerificarEstadoUtilizador(string utilizadorId)
    {
        var r = await TryGetAsync<UtilizadorEstadoDTO>(
            $"api/Utilizadores/{utilizadorId}/estado",
            $"api/utilizadores/{utilizadorId}/estado",
            $"api/Utilizadores/estado/{utilizadorId}");

        if (r.Success && r.Data is not null)
            return r;

        // fallback: algumas APIs devolvem uma string direta
        var s = await TryGetAsync<string>(
            $"api/Utilizadores/{utilizadorId}/estado",
            $"api/Utilizadores/estado/{utilizadorId}");

        if (s.Success && !string.IsNullOrWhiteSpace(s.Data))
            return ApiResponse<UtilizadorEstadoDTO>.Ok(new UtilizadorEstadoDTO { Estado = s.Data! }, s.StatusCode);

        return ApiResponse<UtilizadorEstadoDTO>.Fail(r.ErrorMessage ?? s.ErrorMessage ?? "Erro ao verificar estado.", r.StatusCode ?? s.StatusCode);
    }

    public async Task<List<CategoriaDTO>?> GetCategorias()
    {
        var r = await TryGetAsync<List<CategoriaDTO>>(
            "api/Categorias",
            "api/categorias");
        return r.Success ? r.Data : null;
    }
    public async Task<List<ModoEntregaDTO>?> GetModosEntrega()
    {
        var r = await TryGetAsync<List<ModoEntregaDTO>>(
            "api/ModosEntrega",
            "api/modosentrega",
            "api/modos-entrega",
            "api/modosentrega/listar");

        return r.Success ? r.Data : null;
    }
    public Task<ApiResponse<ProdutoDTO>> ObterProdutoPorId(int produtoId)
        => TryGetAsync<ProdutoDTO>($"api/Produtos/{produtoId}", $"api/produtos/{produtoId}");

    public async Task<List<ProdutoDTO>?> GetProdutosEspecificos(string tipo, int id)
    {
        var t = (tipo ?? string.Empty).Trim().ToLowerInvariant();

        ApiResponse<List<ProdutoDTO>> r;
        if (t is "categoria" or "categorias")
        {
            r = await TryGetAsync<List<ProdutoDTO>>(
                $"api/Produtos/cliente?categoriaId={id}",
                $"api/produtos/cliente?categoriaId={id}",
                $"api/Produtos?categoriaId={id}");
        }
        else
        {
            r = await TryGetAsync<List<ProdutoDTO>>(
                $"api/Produtos/{t}/{id}",
                $"api/produtos/{t}/{id}");
        }

        return r.Success ? r.Data : null;
    }

    public async Task<ApiResponse<List<ProdutoFavorito>>> GetFavoritos()
    {
        await ApplyAuthAsync();

        var urls = new[] { "api/Favoritos", "api/favoritos" };
        foreach (var url in urls)
        {
            HttpResponseMessage response;
            try
            {
                response = await _http.GetAsync(url);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProdutoFavorito>>.Fail(ex.Message);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                continue;

            if (response.StatusCode == HttpStatusCode.NoContent)
                return ApiResponse<List<ProdutoFavorito>>.Ok(new List<ProdutoFavorito>(), (int)response.StatusCode);

            if (!response.IsSuccessStatusCode)
                return ApiResponse<List<ProdutoFavorito>>.Fail(await ReadErrorAsync(response) ?? "Erro na API.", (int)response.StatusCode);

            var data = await ReadJsonAsync<List<ProdutoFavorito>>(response) ?? new List<ProdutoFavorito>();
            return ApiResponse<List<ProdutoFavorito>>.Ok(data, (int)response.StatusCode);
        }

        return ApiResponse<List<ProdutoFavorito>>.Fail("Endpoint não encontrado.", 404);
    }

    public Task<ApiResponse<bool>> AdicionarFavorito(int produtoId)
        => TryPostAsync(new { }, $"api/Favoritos/{produtoId}", $"api/favoritos/{produtoId}");

    public Task<ApiResponse<bool>> RemoverFavorito(int produtoId)
        => TryDeleteAsync($"api/Favoritos/{produtoId}", $"api/favoritos/{produtoId}");


    public async Task<ApiResponse<List<ItemCarrinhoDTO>>> GetCarrinhoCompras()
    {
        var r = await TryGetAsync<List<ItemCarrinhoDTO>>(
            "api/Carrinhos",
            "api/carrinhos");

        if (r.StatusCode == 404)
            return ApiResponse<List<ItemCarrinhoDTO>>.Ok(new List<ItemCarrinhoDTO>(), 200);

        return r.Success
            ? ApiResponse<List<ItemCarrinhoDTO>>.Ok(r.Data ?? new List<ItemCarrinhoDTO>(), r.StatusCode)
            : ApiResponse<List<ItemCarrinhoDTO>>.Fail(r.ErrorMessage ?? "Erro ao obter carrinho.", r.StatusCode);
    }

    public Task<ApiResponse<bool>> AdicionarProdutoCarrinho(ItemCarrinhoDTO itemCarrinhoCompra)
        => TryPostAsync(itemCarrinhoCompra,
            "api/Carrinhos",
            "api/carrinhos");

    public Task<ApiResponse<bool>> RemoverProdutoCarrinho(int produtoId)
        => TryDeleteAsync(
            $"api/Carrinhos/{produtoId}",
            $"api/carrinhos/{produtoId}");

    public async Task<ApiResponse<bool>> AtualizarQuantidadeProdutoCarrinho(int produtoId, decimal novaQuantidade)
    {
        var body = new { novaQuantidade };

        var r = await TryPutAsync(body,
            $"api/Carrinhos/{produtoId}/quantidade",
            $"api/carrinhos/{produtoId}/quantidade",
            $"api/Carrinhos/{produtoId}?novaQuantidade={novaQuantidade}",
            $"api/carrinhos/{produtoId}?novaQuantidade={novaQuantidade}");

        return r;
    }

    public async Task<ApiResponse<bool>> LimparCarrinhoCompras()
    {
        var del = await TryDeleteAsync(
            "api/Carrinhos/limpar",
            "api/carrinhos/limpar",
            "api/Carrinhos",
            "api/carrinhos");

        if (del.Success)
            return del;

        var post = await TryPostAsync(new { },
            "api/Carrinhos/limpar",
            "api/carrinhos/limpar");

        return post;
    }


    public async Task<ApiResponse<EncomendaCriadaDTO>> CriarEncomendaAsync(EncomendaDTO encomenda)
    {
        var r = await TryPostAsync<EncomendaDTO, EncomendaCriadaDTO>(encomenda,
            "api/Encomendas",
            "api/encomendas",
            "api/Encomendas/criar",
            "api/encomendas/criar");

        if (r.Success && r.Data is null)
            return ApiResponse<EncomendaCriadaDTO>.Ok(
                new EncomendaCriadaDTO { EncomendaId = 0, PrecoTotal = 0 },
                r.StatusCode);

        return r.Success
            ? ApiResponse<EncomendaCriadaDTO>.Ok(r.Data!, r.StatusCode)
            : ApiResponse<EncomendaCriadaDTO>.Fail(r.ErrorMessage ?? "Erro ao criar encomenda.", r.StatusCode);
    }

    public Task<ApiResponse<List<EncomendaViewDTO>>> ObterEncomendasDoUserAsync()
        => TryGetAsync<List<EncomendaViewDTO>>(
            "api/Encomendas",
            "api/encomendas");

    public async Task<ApiResponse<bool>> CancelarEncomendaAsync(int encomendaId)
    {
        var r = await TryPostAsync(new { },
            $"api/Encomendas/{encomendaId}/cancelar",
            $"api/encomendas/{encomendaId}/cancelar",
            $"api/Encomendas/cancelar/{encomendaId}");

        if (r.Success)
            return r;

        return await TryPutAsync(new { },
            $"api/Encomendas/{encomendaId}/cancelar",
            $"api/encomendas/{encomendaId}/cancelar");
    }

    public async Task<ApiResponse<bool>> PagarEncomendaAsync(int encomendaId)
    {
        var r = await TryPostAsync(new { },
            $"api/Encomendas/{encomendaId}/pagar",
            $"api/encomendas/{encomendaId}/pagar",
            $"api/Encomendas/pagar/{encomendaId}");

        if (r.Success)
            return r;

        return await TryPutAsync(new { },
            $"api/Encomendas/{encomendaId}/pagar",
            $"api/encomendas/{encomendaId}/pagar");
    }


    public async Task<List<ProdutoDTO>?> GetProdutosFornecedorAsync(string fornecedorId, bool incluirInativos)
    {
        var r = await TryGetAsync<List<ProdutoDTO>>(
            "api/Produtos/meus",
            "api/produtos/meus",
            $"api/Produtos/fornecedor/{fornecedorId}?incluirInativos={incluirInativos}",
            $"api/produtos/fornecedor/{fornecedorId}?incluirInativos={incluirInativos}");

        return r.Success ? r.Data : null;
    }

    public Task<ApiResponse<ProdutoDTO>> CriarProdutoAsync(ProdutoDTO produto)
        => TryPostAsync<ProdutoDTO, ProdutoDTO>(produto,
            "api/Produtos",
            "api/produtos");

    public Task<ApiResponse<ProdutoDTO>> AtualizarProdutoAsync(ProdutoDTO produto)
        => TryPutAsync<ProdutoDTO, ProdutoDTO>(produto,
            $"api/Produtos/{produto.Id}",
            $"api/produtos/{produto.Id}");

    public Task<ApiResponse<bool>> RemoverProdutoAsync(int produtoId)
        => TryDeleteAsync(
            $"api/Produtos/{produtoId}",
            $"api/produtos/{produtoId}",
            $"api/Produtos/remover/{produtoId}",
            $"api/produtos/remover/{produtoId}");
    public Task<ApiResponse<List<VendaFornecedorLinhaViewDTO>>> ObterHistoricoVendasFornecedorAsync(
    bool incluirNaoPagas = false,
    bool incluirCanceladas = false)
    {
        var qs = $"?incluirNaoPagas={incluirNaoPagas}&incluirCanceladas={incluirCanceladas}";

        return TryGetAsync<List<VendaFornecedorLinhaViewDTO>>(
            $"api/Vendas/meus{qs}",
            $"api/vendas/meus{qs}",
            $"api/Fornecedor/vendas{qs}",
            $"api/fornecedor/vendas{qs}");
    }
}

