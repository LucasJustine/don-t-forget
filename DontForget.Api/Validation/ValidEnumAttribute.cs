using System.ComponentModel.DataAnnotations;

namespace DontForget.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class ValidEnumAttribute(Type enumType) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null or "") return ValidationResult.Success;

        if (value is string s
            && Enum.GetNames(enumType).Contains(s, StringComparer.OrdinalIgnoreCase))
            return ValidationResult.Success;

        return new ValidationResult(
            $"Valeur invalide. Valeurs possibles : {string.Join(", ", Enum.GetNames(enumType))}.",
            context.MemberName is { } m ? [m] : null);
    }
}
