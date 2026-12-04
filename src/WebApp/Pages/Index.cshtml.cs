using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;

namespace Enfo.WebApp.Pages;

public class IndexModel : PageModel
{
    public IReadOnlyList<EnforcementOrderSummaryView> CurrentProposedOrders { get; private set; } = null!;
    public IReadOnlyList<EnforcementOrderSummaryView> RecentExecutedOrders { get; private set; } = null!;

    public async Task OnGetAsync([FromServices] IEnforcementOrderRepository repository,
        CancellationToken token = default)
    {
        CurrentProposedOrders = await repository.ListCurrentProposedEnforcementOrdersAsync(token);
        RecentExecutedOrders = await repository.ListRecentlyExecutedEnforcementOrdersAsync(token);
    }
}
