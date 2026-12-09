using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.WebApp.Pages;

namespace WebAppTests.Pages;

[TestFixture]
public class RecentExecutedTests
{
    [Test]
    public async Task OnGet_ReturnsWithOrders()
    {
        var list = ResourceHelper.GetEnforcementOrderDetailedViewList();
        var repo = Substitute.For<IEnforcementOrderRepository>();
        repo.ListRecentlyExecutedEnforcementOrdersAsync().Returns(list);
        var page = new RecentExecutedModel();

        await page.OnGetAsync(repo);

        page.Orders.Should().BeEquivalentTo(list);
    }

    [Test]
    public async Task OnGet_GivenNoResults_ReturnsWithEmptyOrders()
    {
        var repo = Substitute.For<IEnforcementOrderRepository>();
        repo.ListRecentlyExecutedEnforcementOrdersAsync().Returns(null as IReadOnlyList<EnforcementOrderDetailedView>);
        var page = new RecentExecutedModel();

        await page.OnGetAsync(repo);

        page.Orders.Should().BeNull();
    }
}
