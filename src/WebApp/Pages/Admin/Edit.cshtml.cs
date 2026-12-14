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
public class EditModel(
    IEnforcementOrderRepository orderRepository,
    ILegalAuthorityRepository legalAuthorityRepository,
    IEpdContactRepository contactRepository)
    : PageModel
{
    [FromRoute]
    public int Id { get; set; }

    [BindProperty]
    public EnforcementOrderUpdate Item { get; set; } = null!;

    [BindProperty, HiddenInput]
    public string OriginalOrderNumber { get; set; } = null!;

    public SelectList EpdContactsSelectList { get; private set; } = null!;
    public SelectList LegalAuthoritiesSelectList { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(CancellationToken token = default)
    {
        if (Id == 0) return RedirectToPage("Index");

        var originalItem = await orderRepository.GetAdminViewAsync(Id, token);
        if (originalItem == null) return NotFound("ID not found.");

        if (originalItem.Deleted)
        {
            TempData.SetDisplayMessage(DisplayMessage.AlertContext.Warning,
                "This Enforcement Order is deleted and cannot be edited.");
            return RedirectToPage("Details", new { Id });
        }

        Item = new EnforcementOrderUpdate(originalItem);
        OriginalOrderNumber = originalItem.OrderNumber;

        await PopulateSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync([FromServices] IValidator<EnforcementOrderUpdate> validator,
        CancellationToken token = default)
    {
        var originalItem = await orderRepository.GetAdminViewAsync(Id, token);
        if (originalItem == null || originalItem.Deleted) return BadRequest();

        await validator.ApplyValidationAsync(Item, ModelState, Id);

        if (!ModelState.IsValid)
        {
            OriginalOrderNumber = originalItem.OrderNumber;
            await PopulateSelectListsAsync();
            return Page();
        }

        await orderRepository.UpdateAsync(originalItem.Id, Item, token);
        TempData.SetDisplayMessage(DisplayMessage.AlertContext.Success,
            "The Enforcement Order has been successfully updated.");
        return RedirectToPage("Details", new { Id });
    }

    private async Task PopulateSelectListsAsync()
    {
        LegalAuthoritiesSelectList = new SelectList(await legalAuthorityRepository.ListAsync(),
            nameof(LegalAuthorityViewDto.Id), nameof(LegalAuthorityViewDto.AuthorityName));
        EpdContactsSelectList = new SelectList(await contactRepository.ListAsync(),
            nameof(EpdContactViewDto.Id), nameof(EpdContactViewDto.AsLinearString));
    }
}
