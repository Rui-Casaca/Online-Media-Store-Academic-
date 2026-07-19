namespace MyMedia.Admin.Components.Shared.Filters
{
    public class FilterModel
    {
        // -------------------------
        // USERS (clientes/fornecedores/funcionários)
        // -------------------------
        public string Nome { get; set; } = string.Empty;
        public string Apelido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // -------------------------
        // PRODUTOS
        // -------------------------
        public string NomeProduto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string ModoEntrega { get; set; } = string.Empty;
        public string EstadoProduto { get; set; } = string.Empty;
        public string Disponivel { get; set; } = string.Empty; // "true" | "false" | ""
        public string Origem { get; set; } = string.Empty;

        // -------------------------
        // CATEGORIAS
        // -------------------------
        public string NomeCategoria { get; set; } = string.Empty;
        public string CategoriaPai { get; set; } = string.Empty;

        // -------------------------
        // MODOS DE ENTREGA
        // -------------------------
        public string NomeModoEntrega { get; set; } = string.Empty;
        public string DetalheModoEntrega { get; set; } = string.Empty;

        // -------------------------
        // ENCOMENDAS
        // -------------------------
        public string EmailCliente { get; set; } = string.Empty;
        public string NomeCliente { get; set; } = string.Empty;
        public string ApelidoCliente { get; set; } = string.Empty;
        public long? NifCliente { get; set; } = null;

        public string EstadoEncomenda { get; set; } = string.Empty;
        public string Pagamento { get; set; } = string.Empty;         // "true" | "false" | ""
        public string PagamentoInterno { get; set; } = string.Empty;  // "true" | "false" | ""
        public System.DateTime? DataEncomenda { get; set; } = null;
        public string ProdutoEncomenda { get; set; } = string.Empty;

        // -------------------------
        // Helpers
        // -------------------------
        public void ClearAll()
        {
            Nome = string.Empty;
            Apelido = string.Empty;
            Email = string.Empty;

            NomeProduto = string.Empty;
            Categoria = string.Empty;
            ModoEntrega = string.Empty;
            EstadoProduto = string.Empty;
            Disponivel = string.Empty;
            Origem = string.Empty;

            NomeCategoria = string.Empty;
            CategoriaPai = string.Empty;

            NomeModoEntrega = string.Empty;
            DetalheModoEntrega = string.Empty;

            EmailCliente = string.Empty;
            NomeCliente = string.Empty;
            ApelidoCliente = string.Empty;
            NifCliente = null;

            EstadoEncomenda = string.Empty;
            Pagamento = string.Empty;
            PagamentoInterno = string.Empty;
            DataEncomenda = null;
            ProdutoEncomenda = string.Empty;
        }
    }
}
