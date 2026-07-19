namespace MyMedia.Rcl.ApiClient.Data.Validations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class ValidarNifAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success; 

        if (value is not long nif)
            return new ValidationResult("O NIF é inválido.");

        var nifStr = nif.ToString();
        if (nifStr.Length != 9)
            return new ValidationResult("O NIF deve conter exatamente 9 dígitos.");

        var primeiro = nifStr[0] - '0';
        if (primeiro < 1 || primeiro > 9)
            return new ValidationResult("O NIF é inválido.");

        int total = 0;
        for (int i = 0; i < 8; i++)
        {
            total += (nifStr[i] - '0') * (9 - i);
        }

        int digito = 11 - total % 11;
        if (digito >= 10) digito = 0;

        return digito == nifStr[8] - '0'
            ? ValidationResult.Success
            : new ValidationResult("O NIF é inválido.");
    }
}
