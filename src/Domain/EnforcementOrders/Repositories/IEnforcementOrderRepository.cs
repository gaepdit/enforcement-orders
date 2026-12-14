using Enfo.Domain.Attachments;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EnforcementOrders.Specs;
using Enfo.Domain.Pagination;
using Microsoft.AspNetCore.Http;

namespace Enfo.Domain.EnforcementOrders.Repositories;

public interface IEnforcementOrderRepository : IDisposable
{
    Task<EnforcementOrderDetailedView> GetAsync(int id, CancellationToken token = default);
    Task<EnforcementOrderAdminView> GetAdminViewAsync(int id, CancellationToken token = default);
    Task<AttachmentView> GetAttachmentAsync(Guid id, CancellationToken token = default);

    Task<PaginatedResult<EnforcementOrderSummaryView>> ListAsync(EnforcementOrderSpec spec, PaginationSpec paging,
        CancellationToken token = default);

    Task<PaginatedResult<EnforcementOrderDetailedView>> ListDetailedAsync(EnforcementOrderSpec spec,
        PaginationSpec paging, CancellationToken token = default);

    Task<PaginatedResult<EnforcementOrderAdminSummaryView>> ListAdminAsync(EnforcementOrderAdminSpec spec,
        PaginationSpec paging, CancellationToken token = default);

    Task<bool> OrderNumberExistsAsync(string orderNumber, int? ignoreId = null, CancellationToken token = default);

    Task<IReadOnlyList<EnforcementOrderDetailedView>> ListCurrentProposedEnforcementOrdersAsync(
        CancellationToken token = default);

    Task<IReadOnlyList<EnforcementOrderDetailedView>> ListRecentlyExecutedEnforcementOrdersAsync(
        CancellationToken token = default);

    Task<IReadOnlyList<EnforcementOrderAdminSummaryView>> ListDraftEnforcementOrdersAsync(
        CancellationToken token = default);

    Task<IReadOnlyList<EnforcementOrderAdminSummaryView>> ListPendingEnforcementOrdersAsync(
        CancellationToken token = default);

    Task<int> CreateAsync(EnforcementOrderCreate resource, CancellationToken token = default);
    Task UpdateAsync(int id, EnforcementOrderUpdate resource, CancellationToken token = default);
    Task AddAttachmentAsync(int orderId, IFormFile file, CancellationToken token = default);
    Task DeleteAttachmentAsync(int orderId, Guid attachmentId, CancellationToken token = default);
    Task DeleteAsync(int id, CancellationToken token = default);
    Task RestoreAsync(int id, CancellationToken token = default);
}
