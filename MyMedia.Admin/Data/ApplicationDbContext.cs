namespace MyMedia.Admin.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<ModoEntrega> ModosEntrega { get; set; }
        public DbSet<Encomenda> Encomendas { get; set; }
        public DbSet<EncomendaItem> EncomendaItems { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }
        public DbSet<CarrinhoCompras> CarrinhosCompras { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Produto -> Categoria
            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Produto -> Fornecedor (ApplicationUser)
            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Fornecedor)
                .WithMany()
                .HasForeignKey(p => p.FornecedorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Encomenda -> Cliente (ApplicationUser)
            modelBuilder.Entity<Encomenda>()
                .HasOne(e => e.Cliente)
                .WithMany()
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Encomenda -> ModoEntrega 
            modelBuilder.Entity<Encomenda>()
                .HasOne(e => e.ModoEntrega)
                .WithMany()
                .HasForeignKey(e => e.ModoEntregaId)
                .OnDelete(DeleteBehavior.SetNull);

            // Encomenda -> Itens (cascade)
            modelBuilder.Entity<Encomenda>()
                .HasMany(e => e.ProdutosEncomendados)
                .WithOne(i => i.Encomenda)
                .HasForeignKey(i => i.EncomendaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Item -> Produto
            modelBuilder.Entity<EncomendaItem>()
                .HasOne(i => i.Produto)
                .WithMany()
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
