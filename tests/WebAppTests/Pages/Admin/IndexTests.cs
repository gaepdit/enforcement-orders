using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.WebApp.Pages.Admin;

namespace WebAppTests.Pages.Admin;

[TestFixture]
public class IndexTests
{
    [Test]
    public async Task OnGet_ReturnsWithOrders()
    {
        var list = ResourceHelper.GetEnforcementOrderDetailedViewList();
        var adminList = ResourceHelper.GetEnforcementOrderAdminSummaryViewList();
        var repo = Substitute.For<IEnforcementOrderRepository>();
        repo.ListCurrentProposedEnforcementOrdersAsync().Returns(list);
        repo.ListRecentlyExecutedEnforcementOrdersAsync().Returns(list);
        repo.ListPendingEnforcementOrdersAsync().Returns(adminList);
        repo.ListDraftEnforcementOrdersAsync().Returns(adminList);
        var page = new IndexModel(repo);

        await page.OnGetAsync();

        using (new AssertionScope())
        {
            page.CurrentProposedOrders.Should().BeEquivalentTo(list);
            page.RecentExecutedOrders.Should().BeEquivalentTo(list);
            page.PendingOrders.Should().BeEquivalentTo(adminList);
            page.DraftOrders.Should().BeEquivalentTo(adminList);
        }
    }

    [Test]
    public async Task OnGet_GivenNoResults_ReturnsWithEmptyOrders()
    {
        var repo = Substitute.For<IEnforcementOrderRepository>();
        var page = new IndexModel(repo);

        await page.OnGetAsync();

        using (new AssertionScope())
        {
            page.CurrentProposedOrders.Should().BeEmpty();
            page.RecentExecutedOrders.Should().BeEmpty();
            page.PendingOrders.Should().BeEmpty();
            page.DraftOrders.Should().BeEmpty();
        }
    }
}
