using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.EpdContacts;
using Enfo.Domain.EpdContacts.Resources;
using Enfo.Domain.LegalAuthorities;
using Enfo.Domain.LegalAuthorities.Resources;
using Enfo.WebApp.Models;
using Enfo.WebApp.Pages.Admin;
using Enfo.WebApp.Platform.PageModelHelpers;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace WebAppTests.Pages.Admin;

[TestFixture]
public class EditTests
{
    [Test]
    public async Task OnGet_ReturnsWithItem()
    {
        var item = ResourceHelper.GetEnforcementOrderAdminView(1);
        var orderRepo = Substitute.For<IEnforcementOrderRepository>();
        orderRepo.GetAdminViewAsync(Arg.Any<int>()).Returns(item);
        var legalRepo = Substitute.For<ILegalAuthorityRepository>();
        legalRepo.ListAsync().Returns(new List<LegalAuthorityViewDto>());
        var contactRepo = Substitute.For<IEpdContactRepository>();
        contactRepo.ListAsync().Returns(new List<EpdContactViewDto>());
        var page = new EditModel(orderRepo, legalRepo, contactRepo) { Id = 1 };

        await page.OnGetAsync();

        using (new AssertionScope())
        {
            page.Item.Should().BeEquivalentTo(new EnforcementOrderUpdate(item));
            page.Id.Should().Be(item.Id);
            page.OriginalOrderNumber.Should().Be(item.OrderNumber);
        }
    }

    [Test]
    public async Task OnGet_GivenInvalidId_ReturnsNotFound()
    {
        var orderRepo = Substitute.For<IEnforcementOrderRepository>();
        orderRepo.GetAdminViewAsync(Arg.Any<int>()).Returns(null as EnforcementOrderAdminView);
        var page = new EditModel(orderRepo, Substitute.For<ILegalAuthorityRepository>(),
            Substitute.For<IEpdContactRepository>()) { Id = -1 };

        var result = await page.OnGetAsync();

        using (new AssertionScope())
        {
            result.Should().BeOfType<NotFoundObjectResult>();
            page.Item.Should().BeNull();
        }
    }

    [Test]
    public async Task OnGet_GivenDeletedItem_RedirectsWithDisplayMessage()
    {
        var item = ResourceHelper.GetEnforcementOrderAdminViewList().First(e => e.Deleted);
        var orderRepo = Substitute.For<IEnforcementOrderRepository>();
        orderRepo.GetAdminViewAsync(Arg.Any<int>()).Returns(item);

        // Initialize Page TempData
        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());
        var page = new EditModel(orderRepo, Substitute.For<ILegalAuthorityRepository>(),
                Substitute.For<IEpdContactRepository>())
            { TempData = tempData, Id = item.Id };

        var result = await page.OnGetAsync();

        var expected = new DisplayMessage(DisplayMessage.AlertContext.Warning,
            "This Enforcement Order is deleted and cannot be edited.");

        using (new AssertionScope())
        {
            page.TempData.GetDisplayMessage().Should().BeEquivalentTo(expected);
            result.Should().BeOfType<RedirectToPageResult>();
            ((RedirectToPageResult)result).PageName.Should().Be("Details");
            ((RedirectToPageResult)result).RouteValues!["id"].Should().Be(item.Id);
        }
    }

    [Test]
    public async Task OnPost_GivenInvalidId_ReturnsNotFound()
    {
        var orderRepo = Substitute.For<IEnforcementOrderRepository>();
        orderRepo.GetAdminViewAsync(Arg.Any<int>()).Returns(null as EnforcementOrderAdminView);
        var validator = Substitute.For<IValidator<EnforcementOrderUpdate>>();
        validator.ValidateAsync(Arg.Any<EnforcementOrderUpdate>(), CancellationToken.None)
            .Returns(new ValidationResult());
        var page = new EditModel(orderRepo, Substitute.For<ILegalAuthorityRepository>(),
            Substitute.For<IEpdContactRepository>())
        {
            Item = new EnforcementOrderUpdate(),
        };

        var result = await page.OnPostAsync(validator);

        result.Should().BeOfType<BadRequestResult>();
    }

    [Test]
    public async Task OnPost_GivenDeletedItem_RedirectsWithDisplayMessage()
    {
        var item = ResourceHelper.GetEnforcementOrderAdminViewList().First(e => e.Deleted);
        var orderRepo = Substitute.For<IEnforcementOrderRepository>();
        orderRepo.GetAdminViewAsync(Arg.Any<int>()).Returns(item);
        var validator = Substitute.For<IValidator<EnforcementOrderUpdate>>();
        validator.ValidateAsync(Arg.Any<EnforcementOrderUpdate>(), CancellationToken.None)
            .Returns(new ValidationResult());

        var page = new EditModel(orderRepo, Substitute.For<ILegalAuthorityRepository>(),
            Substitute.For<IEpdContactRepository>())
        {
            Item = new EnforcementOrderUpdate(),
            Id = item.Id,
        };

        var result = await page.OnPostAsync(validator);

        result.Should().BeOfType<BadRequestResult>();
    }
}
