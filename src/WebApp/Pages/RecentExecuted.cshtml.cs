using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;

namespace Enfo.WebApp.Pages;

public class RecentExecutedModel : PageModel
{
    public IReadOnlyList<EnforcementOrderDetailedView> Orders { get; private set; } = null!;

    public async Task OnGetAsync([FromServices] IEnforcementOrderRepository repository,
        CancellationToken token = default) =>
        Orders = await repository.ListRecentlyExecutedEnforcementOrdersAsync(token);
}
