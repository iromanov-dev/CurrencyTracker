namespace CurrencyLoader.Cbr;

public sealed class CbrOptions
{
    public const string SectionName = "Cbr";

    public string Url { get; set; } = "http://www.cbr.ru/scripts/XML_daily.asp";

    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(1);
}
