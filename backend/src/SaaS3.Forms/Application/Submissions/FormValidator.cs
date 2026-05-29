using System.Text.Json;
using System.Text.RegularExpressions;

namespace SaaS3.Forms.Application.Submissions;

public sealed class FormValidationError
{
    public string FieldId { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public sealed class FormFieldSchema
{
    public string Id { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public bool Required { get; init; }
}

public sealed class FormSectionSchema
{
    public List<FormFieldSchema> Fields { get; init; } = [];
}

public sealed class FormRootSchema
{
    public List<FormSectionSchema> Sections { get; init; } = [];
}

public static class FormValidator
{
    public static List<FormValidationError> Validate(
        string? schemaJson,
        Dictionary<string, string> answers)
    {
        var errors = new List<FormValidationError>();

        if (string.IsNullOrWhiteSpace(schemaJson))
            return errors;

        FormRootSchema? schema;
        try
        {
            schema = JsonSerializer.Deserialize<FormRootSchema>(schemaJson);
        }
        catch
        {
            return errors;
        }

        if (schema?.Sections is null)
            return errors;

        foreach (var section in schema.Sections)
        {
            if (section.Fields is null) continue;

            foreach (var field in section.Fields)
            {
                var value = answers.GetValueOrDefault(field.Id) ?? string.Empty;

                // Required validation
                if (field.Required && string.IsNullOrWhiteSpace(value))
                {
                    errors.Add(new FormValidationError
                    {
                        FieldId = field.Id,
                        Message = $"{field.Label} é obrigatório"
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(value))
                    continue;

                // Type-specific validation
                var typeError = ValidateByType(field.Type, value);
                if (typeError is not null)
                {
                    errors.Add(new FormValidationError
                    {
                        FieldId = field.Id,
                        Message = typeError
                    });
                }
            }
        }

        return errors;
    }

    private static string? ValidateByType(string type, string value)
    {
        return type switch
        {
            "Email" => !Regex.IsMatch(value, @"^[^\s@]+@[^\s@]+\.[^\s@]+$")
                ? "Email inválido"
                : null,

            "Cpf" => ValidateCpf(value),

            "Cnpj" => ValidateCnpj(value),

            "Phone" => ValidatePhone(value),

            "Cep" => ValidateCep(value),

            "Url" => !Regex.IsMatch(value, @"^https?://")
                ? "URL inválida"
                : null,

            "Currency" => ValidateCurrency(value),

            _ => null
        };
    }

    private static string? ValidateCpf(string value)
    {
        var digits = Regex.Replace(value, @"\D", "");
        if (digits.Length != 11)
            return "CPF inválido";

        // Simple CPF validation
        var cpf = digits;
        var sum1 = 0;
        for (var i = 0; i < 9; i++)
            sum1 += (cpf[i] - '0') * (10 - i);
        var r1 = sum1 % 11;
        var d1 = r1 < 2 ? 0 : 11 - r1;

        if (cpf[9] - '0' != d1) return "CPF inválido";

        var sum2 = 0;
        for (var i = 0; i < 10; i++)
            sum2 += (cpf[i] - '0') * (11 - i);
        var r2 = sum2 % 11;
        var d2 = r2 < 2 ? 0 : 11 - r2;

        if (cpf[10] - '0' != d2) return "CPF inválido";

        return null;
    }

    private static string? ValidateCnpj(string value)
    {
        var digits = Regex.Replace(value, @"\D", "");
        if (digits.Length != 14)
            return "CNPJ inválido";

        var cnpj = digits;
        var sum1 = 0;
        var w1 = new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        for (var i = 0; i < 12; i++)
            sum1 += (cnpj[i] - '0') * w1[i];
        var r1 = sum1 % 11;
        var d1 = r1 < 2 ? 0 : 11 - r1;

        if (cnpj[12] - '0' != d1) return "CNPJ inválido";

        var sum2 = 0;
        var w2 = new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        for (var i = 0; i < 13; i++)
            sum2 += (cnpj[i] - '0') * w2[i];
        var r2 = sum2 % 11;
        var d2 = r2 < 2 ? 0 : 11 - r2;

        if (cnpj[13] - '0' != d2) return "CNPJ inválido";

        return null;
    }

    private static string? ValidatePhone(string value)
    {
        var digits = Regex.Replace(value, @"\D", "");
        if (digits.Length < 10 || digits.Length > 11)
            return "Telefone inválido";
        return null;
    }

    private static string? ValidateCep(string value)
    {
        var digits = Regex.Replace(value, @"\D", "");
        if (digits.Length != 8)
            return "CEP inválido";
        return null;
    }

    private static string? ValidateCurrency(string value)
    {
        var digits = Regex.Replace(value, @"\D", "");
        if (digits.Length == 0 || int.Parse(digits) == 0)
            return "Valor inválido";
        return null;
    }
}
