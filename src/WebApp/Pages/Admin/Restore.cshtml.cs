using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.Identity;
using Enfo.WebApp.Models;
using Enfo.WebApp.Platform.PageModelHelpers;

namespace Enfo.WebApp.Pages.Admin;

[Authorize(Roles = AppRole.OrderAdministrator)]
public class RestoreModel(IEnforcementOrderRepository repository) : PageModel
{
    [FromRoute]
    public int Id { get; set; }

    public EnforcementOrderAdminView Item { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(CancellationToken token)
    {
        if (Id == 0) return RedirectToPage("Index");

        Item = await repository.GetAdminViewAsync(Id, token);
        if (Item == null) return NotFound("ID not found.");
        if (!Item.Deleted) return Forbid();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken token)
    {
        await repository.RestoreAsync(Id, token);
        TempData.SetDisplayMessage(DisplayMessage.AlertContext.Success, "The Order has been successfully restored.");
        return RedirectToPage("Details", new { Id });
    }
}
