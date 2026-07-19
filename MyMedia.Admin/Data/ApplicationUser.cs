namespace MyMedia.Admin.Data
{
    public class ApplicationUser : IdentityUser
    {
        public UserType Tipo { get; set; } = UserType.Cliente;

        [StringLength(100)]
        public string? Nome { get; set; }

        [StringLength(100)]
        public string? Apelido { get; set; }

        [StringLength(100)]
        public string? Rua { get; set; }

        [StringLength(100)]
        public string? Localidade1 { get; set; }

        [StringLength(100)]
        public string? Localidade2 { get; set; }

        [StringLength(100)]
        public string? Pais { get; set; }

        [StringLength(100)]
        public string? Cidade { get; set; }

        public string Estado { get; set; } = EstadoUtilizador.Pendente;

        public DateTime DataRegisto { get; set; } = DateTime.UtcNow;

        [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
        public string? Telemovel { get; set; }

        [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
        public string? CodigoPostal { get; set; }

        [validarNIF(ErrorMessage = "O NIF é inválido.")]
        public long? NIF { get; set; }

        public byte[]? Fotografia { get; set; }
    }
    public class validarNIF : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("O NIF é obrigatório.");

            if (value is not long nif || nif.ToString().Length != 9)
                return new ValidationResult("O NIF deve conter exatamente 9 dígitos.");

            if (!IsValidNIF(nif))
                return new ValidationResult("O NIF é inválido.");

            return ValidationResult.Success;
        }

        private bool IsValidNIF(long nif)
        {
            var nifString = nif.ToString();

            int primeiroDigito = int.Parse(nifString[0].ToString());
            if (primeiroDigito < 1 || primeiroDigito > 9)
                return false;

            int total = 0;
            for (int i = 0; i < 8; i++)
                total += int.Parse(nifString[i].ToString()) * (9 - i);

            int digitoDeControlo = 11 - (total % 11);
            if (digitoDeControlo >= 10) digitoDeControlo = 0;

            return digitoDeControlo == int.Parse(nifString[8].ToString());
        }
    }
}
