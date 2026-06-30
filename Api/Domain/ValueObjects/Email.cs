using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject<string>(conversions: Conversions.EfCoreValueConverter)]
public partial struct Email
{
    private static Validation Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Validation.Invalid("El email no puede estar vacío.");
        }

        if (!value.Contains('@') || value.Split('@').Length != 2)
        {
            return Validation.Invalid("El formato de email no es válido.");
        }

        return Validation.Ok;
    }
}
