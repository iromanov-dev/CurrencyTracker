using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.Options;

namespace CurrencyLoader.Cbr;

public sealed class CbrClient(HttpClient httpClient, IOptions<CbrOptions> options)
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    public async Task<IReadOnlyList<CbrRate>> GetRatesAsync(CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(options.Value.Url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var rates = Parse(stream);
        if (rates.Count == 0)
        {
            throw new InvalidOperationException("ЦБ вернул пустой список валют.");
        }

        return rates;
    }

    private static IReadOnlyList<CbrRate> Parse(Stream xml)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var document = XDocument.Load(xml);
        var rates = new Dictionary<string, decimal>(StringComparer.Ordinal);

        foreach (var valute in document.Descendants("Valute"))
        {
            var code = valute.Element("CharCode")?.Value.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 16)
            {
                continue;
            }

            if (!TryParseRussianDecimal(valute.Element("Nominal")?.Value, out var nominal) || nominal == 0)
            {
                continue;
            }

            if (!TryParseRussianDecimal(valute.Element("Value")?.Value, out var value))
            {
                continue;
            }

            rates[code] = value / nominal;
        }

        return rates.Select(pair => new CbrRate(pair.Key, pair.Value)).ToArray();
    }

    private static bool TryParseRussianDecimal(string? text, out decimal number)
    {
        return decimal.TryParse(text, NumberStyles.Number, RussianCulture, out number);
    }
}
