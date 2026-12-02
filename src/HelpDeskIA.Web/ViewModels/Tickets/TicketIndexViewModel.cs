namespace HelpDeskIA.Web.ViewModels.Tickets;

public sealed class TicketIndexViewModel
{
    public IReadOnlyCollection<TicketViewModel> Items { get; init; } = Array.Empty<TicketViewModel>();

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }
}
