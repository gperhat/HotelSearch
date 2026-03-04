using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace HotelSearch.Api.Utils;

public static class SensitiveDataMasker
{
    private static readonly HashSet<string> SensitiveKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "password",
        "pwd",
        "token",
        "accessToken",
        "refreshToken",
        "email",
        "phone",
        "phoneNumber"
    };

    private static readonly Regex CreditCardRegex =
    new(@"\b(?:\d[ -]*?){13,19}\b", RegexOptions.Compiled);

    private static readonly Regex IbanRegex =
    new(@"\b[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}\b", RegexOptions.Compiled);

    private static readonly Regex OibRegex =
        new(@"\b\d{11}\b", RegexOptions.Compiled);

    private static string MaskCreditCardNumbers(string input)
    {
        return CreditCardRegex.Replace(input, match =>
        {
            var digitsOnly = new string(match.Value.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
                return match.Value;

            var masked = new string('*', digitsOnly.Length - 4) + digitsOnly[^4..];

            // Reconstruct original formatting (spaces/dashes)
            int digitIndex = 0;
            var result = new StringBuilder();

            foreach (var ch in match.Value)
            {
                if (char.IsDigit(ch))
                {
                    result.Append(masked[digitIndex]);
                    digitIndex++;
                }
                else
                {
                    result.Append(ch);
                }
            }

            return result.ToString();
        });
    }


    private static string MaskIban(string input)
    {
        return IbanRegex.Replace(input, match =>
        {
            var iban = match.Value;
            if (iban.Length <= 4)
                return iban;

            var masked = new string('*', iban.Length - 4) + iban[^4..];
            return masked;
        });
    }


    private static string MaskOib(string input)
    {
        return OibRegex.Replace(input, match =>
        {
            var oib = match.Value;
            var masked = new string('*', 7) + oib[^4..]; // maskiramo prvih 7, ostavljamo zadnja 4
            return masked;
        });
    }


    public static string MaskJson(string json)
    {
        try
        {
            var node = JsonNode.Parse(json);
            if (node == null)
                return MaskCreditCardNumbers(json);

            MaskNode(node);

            var maskedJson = node.ToJsonString(new JsonSerializerOptions { WriteIndented = false });

            // Mask credit card numbers
            maskedJson = MaskCreditCardNumbers(maskedJson);

            // Mask IBAN
            maskedJson = MaskIban(maskedJson);

            // Mask OIB
            maskedJson = MaskOib(maskedJson);

            return maskedJson;

        }
        catch
        {
            // Fallback: mask credit cards even if JSON parsing fails
            return MaskCreditCardNumbers(json);
        }
    }

    private static void MaskNode(JsonNode node)
    {
        if (node is JsonObject obj)
        {
            // Use ToList() on the collection of property names via obj.Select
            foreach (var property in obj)
            {
                var key = property.Key;
                if (SensitiveKeys.Contains(key))
                {
                    obj[key] = "***MASKED***";
                }
                else if (obj[key] is JsonNode child)
                {
                    MaskNode(child);
                }
            }
        }
        else if (node is JsonArray arr)
        {
            foreach (var item in arr)
            {
                if (item is JsonNode child)
                {
                    MaskNode(child);
                }
            }
        }
    }
}