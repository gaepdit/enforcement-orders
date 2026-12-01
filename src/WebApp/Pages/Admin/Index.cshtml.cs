using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EnforcementOrders.Specs;
using Enfo.Domain.Pagination;
using System.ComponentModel.DataAnnotations;

namespace Enfo.WebApp.Pages.Admin;

[Authorize]
public class IndexModel(IEnforcementOrderRepository repository) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Enter an Order Number.")]
    public string? FindId { get; set; }

    public IReadOnlyList<EnforcementOrderSummaryView> CurrentProposedOrders { get; private set; } = null!;
    public IReadOnlyList<EnforcementOrderSummaryView> RecentExecutedOrders { get; private set; } = null!;
    public IReadOnlyList<EnforcementOrderAdminSummaryView> PendingOrders { get; private set; } = null!;
    public IReadOnlyList<EnforcementOrderAdminSummaryView> DraftOrders { get; private set; } = null!;

    public async Task OnGetAsync(CancellationToken token = default)
    {
        CurrentProposedOrders = await repository.ListCurrentProposedEnforcementOrdersAsync(token);
        RecentExecutedOrders = await repository.ListRecentlyExecutedEnforcementOrdersAsync(token);
        PendingOrders = await repository.ListPendingEnforcementOrdersAsync(token);
        DraftOrders = await repository.ListDraftEnforcementOrdersAsync(token);
    }

    public async Task<IActionResult> OnPost(CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(FindId)) return RedirectToPage("Index");

        var spec = new EnforcementOrderAdminSpec { OrderNumber = FindId };
        var orders = await repository.ListAdminAsync(spec, new PaginationSpec(1, 1), token);

        return orders.TotalCount == 1 && orders.Items[0] != null
            ? RedirectToPage("Details", new { orders.Items[0].Id })
            : RedirectToPage("/Admin/Search", "search", new { OrderNumber = FindId }, "search-results");
    }
}
