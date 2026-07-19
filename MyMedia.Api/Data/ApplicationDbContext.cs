namespace MyMedia.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Categoria> Categorias { get; set; } = default!;
        public DbSet<Produto> Produtos { get; set; } = default!;
        public DbSet<ModoEntrega> ModosEntrega { get; set; } = default!;
        public DbSet<Encomenda> Encomendas { get; set; } = default!;
        public DbSet<EncomendaItem> EncomendaItems { get; set; } = default!;
        public DbSet<Favorito> Favoritos { get; set; } = default!;
        public DbSet<CarrinhoCompras> CarrinhosCompras { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Produto -> Categoria (igual ao Admin)
            builder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Produto -> Fornecedor (ApplicationUser)
            builder.Entity<Produto>()
                .HasOne(p => p.Fornecedor)
                .WithMany()
                .HasForeignKey(p => p.FornecedorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Encomenda -> Cliente (ApplicationUser)
            builder.Entity<Encomenda>()
                .HasOne(e => e.Cliente)
                .WithMany()
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Encomenda -> ModoEntrega 
            builder.Entity<Encomenda>()
                .HasOne(e => e.ModoEntrega)
                .WithMany()
                .HasForeignKey(e => e.ModoEntregaId)
                .OnDelete(DeleteBehavior.SetNull);

            // Encomenda -> Itens (cascade)
            builder.Entity<Encomenda>()
                .HasMany(e => e.ProdutosEncomendados)
                .WithOne(i => i.Encomenda)
                .HasForeignKey(i => i.EncomendaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Item -> Produto
            builder.Entity<EncomendaItem>()
                .HasOne(i => i.Produto)
                .WithMany()
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
