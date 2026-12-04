using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EnforcementOrders.Specs;
using Enfo.Domain.LegalAuthorities;
using Enfo.Domain.LegalAuthorities.Resources;
using Enfo.Domain.Pagination;
using Enfo.WebApp.Models;
using Enfo.WebApp.Platform.AppConfiguration;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enfo.WebApp.Pages.Admin;

[Authorize]
public class SearchModel(IEnforcementOrderRepository repository, ILegalAuthorityRepository legalAuthority)
    : PageModel
{
    public EnforcementOrderAdminSpec Spec { get; set; } = null!;
    public PaginatedResult<EnforcementOrderAdminSummaryView> SearchResults { get; private set; } = null!;
    public PaginatedResultsDisplay ResultsDisplay => new(Spec, SearchResults);
    public SelectList LegalAuthoritiesSelectList { get; private set; } = null!;
    public bool ShowResults { get; private set; }

    public async Task OnGetAsync(CancellationToken token = default)
    {
        Spec = new EnforcementOrderAdminSpec();
        await GetLegalAuthoritiesSelectListAsync(token);
    }

    public async Task OnGetSearchAsync(EnforcementOrderAdminSpec spec,
        [FromQuery] int p = 1, CancellationToken token = default)
    {
        Spec = spec.TrimAll();
        SearchResults = await repository.ListAdminAsync(spec, new PaginationSpec(p, GlobalConstants.PageSize), token);
        await GetLegalAuthoritiesSelectListAsync(token);
        ShowResults = true;
    }

    private async Task<SelectList> GetLegalAuthoritiesSelectListAsync(CancellationToken token) =>
        LegalAuthoritiesSelectList = new SelectList(await legalAuthority.ListAsync(token: token),
            nameof(LegalAuthorityViewDto.Id), nameof(LegalAuthorityViewDto.AuthorityName));
}
