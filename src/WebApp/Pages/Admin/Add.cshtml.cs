using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EpdContacts;
using Enfo.Domain.EpdContacts.Resources;
using Enfo.Domain.Identity;
using Enfo.Domain.LegalAuthorities;
using Enfo.Domain.LegalAuthorities.Resources;
using Enfo.WebApp.Models;
using Enfo.WebApp.Platform.PageModelHelpers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enfo.WebApp.Pages.Admin;

[Authorize(Roles = AppRole.OrderAdministrator)]
public class AddModel(
    IEnforcementOrderRepository order,
    ILegalAuthorityRepository legalAuthority,
    IEpdContactRepository contact)
    : PageModel
{
    [BindProperty]
    public EnforcementOrderCreate Item { get; set; } = null!;

    public SelectList EpdContactsSelectList { get; private set; } = null!;
    public SelectList LegalAuthoritiesSelectList { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        await PopulateSelectListsAsync();
        Item = new EnforcementOrderCreate();
    }

    public async Task<IActionResult> OnPostAsync([FromServices] IValidator<EnforcementOrderCreate> validator,
        CancellationToken token = default)
    {
        await validator.ApplyValidationAsync(Item, ModelState);

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync();
            return Page();
        }

        var id = await order.CreateAsync(Item, token);
        TempData.SetDisplayMessage(DisplayMessage.AlertContext.Success,
            "The new Enforcement Order has been successfully added.");
        return RedirectToPage("Details", new { id });
    }

    private async Task PopulateSelectListsAsync()
    {
        LegalAuthoritiesSelectList = new SelectList(await legalAuthority.ListAsync(),
            nameof(LegalAuthorityViewDto.Id), nameof(LegalAuthorityViewDto.AuthorityName));
        EpdContactsSelectList = new SelectList(await contact.ListAsync(),
            nameof(EpdContactViewDto.Id), nameof(EpdContactViewDto.AsLinearString));
    }
}
