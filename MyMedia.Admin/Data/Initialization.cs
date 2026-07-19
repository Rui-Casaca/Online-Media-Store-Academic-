namespace MyMedia.Admin.Data
{
    public static class Initialization
    {
        public static async Task CriaDadosIniciais(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IDbContextFactory<ApplicationDbContext> dbFactory,
            string? explicitWebRootPath = null)
        {
            await using var db = await dbFactory.CreateDbContextAsync();

            await db.Database.MigrateAsync();

            var roles = new[]
            {
                Roles.Administrador,
                Roles.Funcionario,
                Roles.FuncionarioPendente,
                Roles.Fornecedor,
                Roles.Cliente
            };

            foreach (var role in roles)
                await EnsureRoleAsync(roleManager, role);

            await EnsureAdminAsync(userManager);

            var fornecedor = await EnsureDemoFornecedorAsync(userManager);
            await EnsureDemoCatalogAsync(db, fornecedor);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                return;

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Falha ao criar role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        private static async Task EnsureAdminAsync(UserManager<ApplicationUser> userManager)
        {
            const string email = "localhost@isec.pt";
            const string password = "Admin.25";

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,

                    Tipo = UserType.Cliente,
                    Estado = EstadoUtilizador.Activo,

                    Nome = "Admin",
                    Apelido = "MyMEDIA",

                    Rua = "Rua Admin, 1",
                    Localidade1 = "Coimbra",
                    Localidade2 = "Centro",
                    Cidade = "Coimbra",
                    Pais = "Portugal",

                    CodigoPostal = "3000-100",
                    Telemovel = "912345678",
                    PhoneNumber = "912345678",

                    NIF = 100000000, 
                    DataRegisto = DateTime.UtcNow,

                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };

                var create = await userManager.CreateAsync(admin, password);
                if (!create.Succeeded)
                    throw new InvalidOperationException(
                        $"Falha ao criar admin '{email}': {string.Join(", ", create.Errors.Select(e => e.Description))}");
            }
            else
            {
                var changed = false;

                if (!admin.EmailConfirmed) { admin.EmailConfirmed = true; changed = true; }
                if (!admin.PhoneNumberConfirmed) { admin.PhoneNumberConfirmed = true; changed = true; }
                if (string.IsNullOrWhiteSpace(admin.PhoneNumber)) { admin.PhoneNumber = "912345678"; changed = true; }

                if (changed)
                {
                    var upd = await userManager.UpdateAsync(admin);
                    if (!upd.Succeeded)
                        throw new InvalidOperationException(
                            $"Falha ao atualizar admin '{email}': {string.Join(", ", upd.Errors.Select(e => e.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(admin, Roles.Administrador))
            {
                var addRole = await userManager.AddToRoleAsync(admin, Roles.Administrador);
                if (!addRole.Succeeded)
                    throw new InvalidOperationException(
                        $"Falha ao adicionar role '{Roles.Administrador}' ao admin '{email}': {string.Join(", ", addRole.Errors.Select(e => e.Description))}");
            }
        }

        // Demo supplier account so the seeded catalog below has a valid FornecedorId to attach to.
        private static async Task<ApplicationUser> EnsureDemoFornecedorAsync(UserManager<ApplicationUser> userManager)
        {
            const string email = "fornecedor.demo@mymedia.pt";
            const string password = "Fornecedor.25";

            var fornecedor = await userManager.FindByEmailAsync(email);

            if (fornecedor == null)
            {
                fornecedor = new ApplicationUser
                {
                    UserName = email,
                    Email = email,

                    Tipo = UserType.Fornecedor,
                    Estado = EstadoUtilizador.Activo,

                    Nome = "Fornecedor",
                    Apelido = "Demo",

                    Rua = "Rua do Comércio, 42",
                    Localidade1 = "Baixa",
                    Localidade2 = "Centro",
                    Cidade = "Coimbra",
                    Pais = "Portugal",

                    CodigoPostal = "3000-200",
                    Telemovel = "913456789",
                    PhoneNumber = "913456789",

                    NIF = 200000000,
                    DataRegisto = DateTime.UtcNow,

                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };

                var create = await userManager.CreateAsync(fornecedor, password);
                if (!create.Succeeded)
                    throw new InvalidOperationException(
                        $"Falha ao criar fornecedor de demonstração '{email}': {string.Join(", ", create.Errors.Select(e => e.Description))}");
            }

            if (!await userManager.IsInRoleAsync(fornecedor, Roles.Fornecedor))
            {
                var addRole = await userManager.AddToRoleAsync(fornecedor, Roles.Fornecedor);
                if (!addRole.Succeeded)
                    throw new InvalidOperationException(
                        $"Falha ao adicionar role '{Roles.Fornecedor}' ao fornecedor '{email}': {string.Join(", ", addRole.Errors.Select(e => e.Description))}");
            }

            return fornecedor;
        }

        // Sample categories/delivery methods/products so a fresh clone shows a populated
        // storefront instead of an empty catalog. Skipped entirely once real data exists.
        private static async Task EnsureDemoCatalogAsync(ApplicationDbContext db, ApplicationUser fornecedor)
        {
            if (await db.Categorias.AnyAsync())
                return;

            var filmes = new Categoria { Nome = "Filmes", Ordem = 1 };
            var series = new Categoria { Nome = "Séries", Ordem = 2 };
            var musica = new Categoria { Nome = "Música", Ordem = 3 };
            var livros = new Categoria { Nome = "Livros", Ordem = 4 };
            var jogos = new Categoria { Nome = "Jogos", Ordem = 5 };

            db.Categorias.AddRange(filmes, series, musica, livros, jogos);

            var envioPostal = new ModoEntrega { Nome = "Envio Postal", Detalhe = "Entrega em 3 a 5 dias úteis" };
            var levantamento = new ModoEntrega { Nome = "Levantamento em Loja", Detalhe = "Disponível no dia seguinte" };
            var digital = new ModoEntrega { Nome = "Download Digital", Detalhe = "Acesso imediato após pagamento" };

            db.ModosEntrega.AddRange(envioPostal, levantamento, digital);

            await db.SaveChangesAsync();

            var produtos = new List<Produto>
            {
                new() { Nome = "O Regresso ao Futuro", Detalhe = "Edição especial em Blu-ray", Origem = "EUA", PrecoBase = 14.99m, PercentagemPlataforma = 10, EmStock = 25, Estado = EstadoProduto.Activo, Categoria = filmes, ModoEntrega = envioPostal, Fornecedor = fornecedor, MaisVendido = true },
                new() { Nome = "A Origem", Detalhe = "Versão digital em 4K", Origem = "EUA", PrecoBase = 9.99m, PercentagemPlataforma = 10, EmStock = 999, Estado = EstadoProduto.Activo, Categoria = filmes, ModoEntrega = digital, Fornecedor = fornecedor },
                new() { Nome = "Dark - Temporada Completa", Detalhe = "3 temporadas em DVD", Origem = "Alemanha", PrecoBase = 24.99m, PercentagemPlataforma = 12, EmStock = 15, Estado = EstadoProduto.Activo, Categoria = series, ModoEntrega = envioPostal, Fornecedor = fornecedor, Promocao = true },
                new() { Nome = "Chernobyl", Detalhe = "Minissérie, versão digital", Origem = "Reino Unido", PrecoBase = 12.99m, PercentagemPlataforma = 10, EmStock = 999, Estado = EstadoProduto.Activo, Categoria = series, ModoEntrega = digital, Fornecedor = fornecedor },
                new() { Nome = "Rumours", Detalhe = "Vinil remasterizado - Fleetwood Mac", Origem = "Reino Unido", PrecoBase = 29.99m, PercentagemPlataforma = 15, EmStock = 10, Estado = EstadoProduto.Activo, Categoria = musica, ModoEntrega = levantamento, Fornecedor = fornecedor, MaisVendido = true },
                new() { Nome = "The Dark Side of the Moon", Detalhe = "CD remasterizado - Pink Floyd", Origem = "Reino Unido", PrecoBase = 15.99m, PercentagemPlataforma = 12, EmStock = 20, Estado = EstadoProduto.Activo, Categoria = musica, ModoEntrega = envioPostal, Fornecedor = fornecedor },
                new() { Nome = "Ensaio Sobre a Cegueira", Detalhe = "Edição de capa mole - José Saramago", Origem = "Portugal", PrecoBase = 11.50m, PercentagemPlataforma = 8, EmStock = 30, Estado = EstadoProduto.Activo, Categoria = livros, ModoEntrega = envioPostal, Fornecedor = fornecedor, Promocao = true },
                new() { Nome = "Duna", Detalhe = "Edição de capa dura - Frank Herbert", Origem = "EUA", PrecoBase = 19.90m, PercentagemPlataforma = 10, EmStock = 18, Estado = EstadoProduto.Activo, Categoria = livros, ModoEntrega = levantamento, Fornecedor = fornecedor },
                new() { Nome = "The Legend of Zelda: Tears of the Kingdom", Detalhe = "Nintendo Switch", Origem = "Japão", PrecoBase = 59.99m, PercentagemPlataforma = 12, EmStock = 12, Estado = EstadoProduto.Activo, Categoria = jogos, ModoEntrega = levantamento, Fornecedor = fornecedor, MaisVendido = true },
                new() { Nome = "Baldur's Gate 3", Detalhe = "PC - chave digital", Origem = "Bélgica", PrecoBase = 49.99m, PercentagemPlataforma = 10, EmStock = 999, Estado = EstadoProduto.Activo, Categoria = jogos, ModoEntrega = digital, Fornecedor = fornecedor }
            };

            db.Produtos.AddRange(produtos);

            await db.SaveChangesAsync();
        }
    }
}
