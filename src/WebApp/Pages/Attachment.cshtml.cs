using Enfo.Domain.Attachments;
using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.Utils;

namespace Enfo.WebApp.Pages;

public class AttachmentModel(IEnforcementOrderRepository repository, IAttachmentStore attachmentStore)
    : PageModel
{
    public async Task<IActionResult> OnGetAsync(Guid? id, string? fileName, CancellationToken token = default)
    {
        if (id == null) return NotFound();

        var item = await repository.GetAttachmentAsync(id.Value, token);
        if (item == null || string.IsNullOrWhiteSpace(item.FileName))
            return NotFound($"Attachment ID not found: {id.Value.ToString()}");

        var order = await repository.GetAdminViewAsync(item.EnforcementOrderId, token);

        if ((User.Identity is null || !User.Identity.IsAuthenticated) && (order.Deleted || !order.IsPublic))
            return NotFound($"Attachment ID not found: {id.Value.ToString()}");

        if (fileName != item.FileName)
            return RedirectToPage("Attachment", new { id, item.FileName });

        var fileBytes = await attachmentStore.GetFileAttachmentAsync(item.AttachmentFileName);

        return fileBytes.Length == 0
            ? NotFound($"File not available: {item.FileName}")
            : File(fileBytes, FileTypes.GetContentType(item.FileExtension));
    }
}
