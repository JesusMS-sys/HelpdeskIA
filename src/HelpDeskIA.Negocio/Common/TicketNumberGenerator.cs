namespace HelpDeskIA.Negocio.Common;

public sealed class TicketNumberGenerator
{
    private const int SuffixLength = 4;

    public string Generate(DateTime utcNow)
    {
        var suffix = Random.Shared.Next(0, 10000).ToString($"D{SuffixLength}");
        return $"T-{utcNow:yyyyMMdd}-{suffix}";
    }
}
