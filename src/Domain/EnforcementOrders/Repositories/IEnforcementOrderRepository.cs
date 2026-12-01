using Enfo.Domain.Attachments;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EnforcementOrders.Specs;
using Enfo.Domain.Pagination;
using Microsoft.AspNetCore.Http;

namespace Enfo.Domain.EnforcementOrders.Repositories;

public interface IEnforcementOrderRepository : IDisposable
{
    Task<EnforcementOrderDetailedView> GetAsync(int id);
    Task<EnforcementOrderAdminView> GetAdminViewAsync(int id, CancellationToken token = default);
    Task<AttachmentView> GetAttachmentAsync(Guid id);

    Task<PaginatedResult<EnforcementOrderSummaryView>> ListAsync(EnforcementOrderSpec spec, PaginationSpec paging,
        CancellationToken token = default);

    Task<PaginatedResult<EnforcementOrderDetailedView>> ListDetailedAsync(EnforcementOrderSpec spec,
        PaginationSpec paging);

    Task<PaginatedResult<EnforcementOrderAdminSummaryView>> ListAdminAsync(EnforcementOrderAdminSpec spec,
        PaginationSpec paging, CancellationToken token = default);

    Task<bool> ExistsAsync(int id, bool onlyPublic = true);
    Task<bool> OrderNumberExistsAsync(string orderNumber, int? ignoreId = null, CancellationToken token = default);
    Task<IReadOnlyList<EnforcementOrderDetailedView>> ListCurrentProposedEnforcementOrdersAsync();
    Task<IReadOnlyList<EnforcementOrderDetailedView>> ListRecentlyExecutedEnforcementOrdersAsync();
    Task<IReadOnlyList<EnforcementOrderAdminSummaryView>> ListDraftEnforcementOrdersAsync();
    Task<IReadOnlyList<EnforcementOrderAdminSummaryView>> ListPendingEnforcementOrdersAsync();
    Task<int> CreateAsync(EnforcementOrderCreate resource);
    Task UpdateAsync(int id, EnforcementOrderUpdate resource, CancellationToken token = default);
    Task AddAttachmentAsync(int orderId, IFormFile file);
    Task DeleteAttachmentAsync(int orderId, Guid attachmentId);
    Task DeleteAsync(int id, CancellationToken token = default);
    Task RestoreAsync(int id, CancellationToken token = default);
}
