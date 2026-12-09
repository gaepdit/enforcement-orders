using Enfo.Domain.EnforcementOrders.Entities;
using Enfo.Domain.Pagination;

namespace Enfo.Domain.EnforcementOrders.Specs;

public static class EnforcementOrderEvaluators
{
    public static IQueryable<EnforcementOrder> ApplySpecFilter(
        [NotNull] this IQueryable<EnforcementOrder> query, [NotNull] EnforcementOrderSpec spec) =>
        query.FilterForOnlyPublic()
            .FilterByFacility(spec.Facility)
            .FilterByCounty(spec.County)
            .FilterByLegalAuth(spec.LegalAuth)
            .FilterByDateRange(spec.FromDate, spec.TillDate, spec.Status)
            .FilterByActivityStatus(spec.Status)
            .FilterByOrderNumber(spec.OrderNumber);

    public static IQueryable<EnforcementOrder> ApplyAdminSpecFilter(
        [NotNull] this IQueryable<EnforcementOrder> query, [NotNull] EnforcementOrderAdminSpec spec) =>
        query.FilterByFacility(spec.Facility)
            .FilterByCounty(spec.County)
            .FilterByLegalAuth(spec.LegalAuth)
            .FilterByDateRange(spec.FromDate, spec.TillDate, spec.Status)
            .FilterByActivityStatus(spec.Status)
            .FilterForAttachments(spec.WithAttachments)
            .FilterByPublicationStatus(spec.Progress)
            .FilterByOrderNumber(spec.OrderNumber)
            .FilterByText(spec.Text)
            .FilterByIsDeleted(spec.ShowDeleted);

    public static IOrderedQueryable<EnforcementOrder> ApplySorting(
        [NotNull] this IQueryable<EnforcementOrder> query, OrderSorting sorting) =>
        sorting switch
        {
            OrderSorting.DateAsc =>
                query.OrderBy(e => e.ExecutedDate ?? e.ProposedOrderPostedDate)
                    .ThenBy(e => e.FacilityName),
            OrderSorting.DateDesc =>
                query.OrderByDescending(e => e.ExecutedDate ?? e.ProposedOrderPostedDate)
                    .ThenBy(e => e.FacilityName),
            OrderSorting.FacilityAsc =>
                query.OrderBy(e => e.FacilityName.TrimStart())
                    .ThenBy(e => e.ExecutedDate ?? e.ProposedOrderPostedDate),
            OrderSorting.FacilityDesc =>
                query.OrderByDescending(e => e.FacilityName.TrimStart())
                    .ThenBy(e => e.ExecutedDate ?? e.ProposedOrderPostedDate),
            _ => query.OrderBy(e => 1),
        };

    public static IQueryable<EnforcementOrder> ApplyPagination(
        [NotNull] this IQueryable<EnforcementOrder> query, [NotNull] PaginationSpec paging) =>
        query.Skip(paging.Skip).Take(paging.Take);
}
