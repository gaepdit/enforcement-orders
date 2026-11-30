using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EnforcementOrders.Specs;
using Enfo.Domain.Pagination;
using Enfo.WebApp.Models;
using Enfo.WebApp.Pages.Admin;
using Enfo.WebApp.Platform.PageModelHelpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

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
            page.Message.Should().BeNull();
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
            page.Message.Should().BeNull();
        }
    }

    [Test]
    public async Task SetDisplayMessage_ReturnsWithDisplayMessage()
    {
        // Initialize Page TempData
        var repo = Substitute.For<IEnforcementOrderRepository>();
        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());
        var page = new IndexModel(repo) { TempData = tempData };

        page.TempData.SetDisplayMessage(DisplayMessage.AlertContext.Info, "Info message");
        await page.OnGetAsync();

        var expected = new DisplayMessage(DisplayMessage.AlertContext.Info, "Info message");
        page.Message.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task Find_GivenExists_ReturnsRedirectToDetails()
    {
        var list = ResourceHelper.GetEnforcementOrderAdminSummaryViewListOfOne();
        var listResult = new PaginatedResult<EnforcementOrderAdminSummaryView>(
            list, 1, new PaginationSpec(1, 1));

        var repo = Substitute.For<IEnforcementOrderRepository>();
        repo.ListAdminAsync(Arg.Any<EnforcementOrderAdminSpec>(), Arg.Any<PaginationSpec>()).Returns(listResult);
        var page = new IndexModel(repo);

        var result = await page.OnGetFindAsync("abc");

        using (new AssertionScope())
        {
            result.Should().BeOfType<RedirectToPageResult>();
            ((RedirectToPageResult)result).PageName.Should().Be("Details");
            ((RedirectToPageResult)result).RouteValues.Should().Contain(
                new KeyValuePair<string, object>("Id", list[0].Id));
        }
    }

    [Test]
    public async Task Find_GivenNotExists_ReturnsRedirectToSearch()
    {
        var list = ResourceHelper.GetEnforcementOrderAdminSummaryViewListOfOne();
        var listResult = new PaginatedResult<EnforcementOrderAdminSummaryView>(
            list, 2, new PaginationSpec(1, 1));

        var repo = Substitute.For<IEnforcementOrderRepository>();
        repo.ListAdminAsync(Arg.Any<EnforcementOrderAdminSpec>(), Arg.Any<PaginationSpec>()).Returns(listResult);
        var page = new IndexModel(repo);

        var result = await page.OnGetFindAsync("abc");

        using (new AssertionScope())
        {
            result.Should().BeOfType<RedirectToPageResult>();
            ((RedirectToPageResult)result).PageName.Should().Be("/Admin/Search");
            ((RedirectToPageResult)result).PageHandler.Should().Be("search");
            ((RedirectToPageResult)result).RouteValues.Should().Contain(
                new KeyValuePair<string, object>("OrderNumber", "abc"));
        }
    }

    [Test]
    public async Task Find_GivenEmptySearch_ReturnsPage()
    {
        var repo = Substitute.For<IEnforcementOrderRepository>();
        var page = new IndexModel(repo);

        var result = await page.OnGetFindAsync(string.Empty);

        using (new AssertionScope())
        {
            result.Should().BeOfType<RedirectToPageResult>();
            ((RedirectToPageResult)result).PageName.Should().Be("Index");
        }
    }
}
