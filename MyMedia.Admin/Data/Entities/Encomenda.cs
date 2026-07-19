namespace MyMedia.Admin.Data.Domain.Entities
{
    public class Encomenda
    {
        public int Id { get; set; }

        public DateTime Data { get; set; } = DateTime.UtcNow;

        public EstadoEncomenda Estado { get; set; } = EstadoEncomenda.Pendente;

        public bool PagamentoEfetuado { get; set; }
        public bool PagamentoConfirmadoInternamente { get; set; }

        [Required, StringLength(100)]
        public string Rua { get; set; } = null!;

        [Required, StringLength(100)]
        public string Localidade1 { get; set; } = null!;

        [Required, RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
        public string CodigoPostal { get; set; } = null!;

        [Required, StringLength(100)]
        public string Cidade { get; set; } = null!;

        [Required, StringLength(100)]
        public string Pais { get; set; } = null!;

        [Required]
        public string ClienteId { get; set; } = null!;

        [JsonIgnore]
        public ApplicationUser Cliente { get; set; } = null!;

        public ICollection<EncomendaItem> ProdutosEncomendados { get; set; } = new List<EncomendaItem>();
        public int? ModoEntregaId { get; set; }

        public ModoEntrega? ModoEntrega { get; set; }
    }
}
