using Enfo.Domain.Attachments;
using Enfo.Domain.EnforcementOrders.Entities;
using Enfo.Domain.EnforcementOrders.Resources;
using Enfo.Domain.Utils;
using Enfo.LocalRepository.Repositories;

namespace LocalRepositoryTests.EnforcementOrderTests;

[TestFixture]
public class UpdateTests
{
    // Sample data for update
    private static EnforcementOrderUpdate GetUpdateResource(EnforcementOrder order) => new()
    {
        Cause = order.Cause,
        County = order.County,
        Requirements = order.Requirements,
        ExecutedDate = order.ExecutedDate.ToDateOnly(),
        FacilityName = order.FacilityName,
        HearingDate = order.HearingDate,
        HearingLocation = order.HearingLocation,
        OrderNumber = order.OrderNumber,
        Progress = order.PublicationStatus == EnforcementOrder.PublicationState.Draft
            ? PublicationProgress.Draft
            : PublicationProgress.Published,
        SettlementAmount = order.SettlementAmount,
        CommentContactId = order.CommentContactId,
        HearingContactId = order.HearingContactId,
        IsExecutedOrder = order.IsExecutedOrder,
        IsHearingScheduled = order.IsHearingScheduled,
        LegalAuthorityId = order.LegalAuthorityId,
        CommentPeriodClosesDate = order.CommentPeriodClosesDate.ToDateOnly(),
        ExecutedOrderPostedDate = order.ExecutedOrderPostedDate.ToDateOnly(),
        ProposedOrderPostedDate = order.ProposedOrderPostedDate.ToDateOnly(),
        HearingCommentPeriodClosesDate = order.HearingCommentPeriodClosesDate.ToDateOnly(),
    };

    [Test]
    public async Task FromValidItem_Updates()
    {
        var original = EnforcementOrderData.EnforcementOrders[0];
        var resource = GetUpdateResource(original);
        resource.Cause = "new text";

        using var repository = new LocalEnforcementOrderRepository(Substitute.For<IAttachmentStore>());

        await repository.UpdateAsync(original.Id, resource);

        var expectedItem = new EnforcementOrderAdminSummaryView(original);
        var updatedItem = await repository.GetAdminViewAsync(original.Id);
        updatedItem.Should().BeEquivalentTo(expectedItem);
    }

    [Test]
    public async Task WithNoChanges_Succeeds()
    {
        var original = EnforcementOrderData.EnforcementOrders[0];
        var resource = GetUpdateResource(original);

        using var repository = new LocalEnforcementOrderRepository(Substitute.For<IAttachmentStore>());

        await repository.UpdateAsync(original.Id, resource);

        var expectedItem = new EnforcementOrderAdminSummaryView(original);
        var updatedItem = await repository.GetAdminViewAsync(original.Id);
        updatedItem.Should().BeEquivalentTo(expectedItem);
    }

    [Test]
    public async Task FromInvalidItem_ThrowsException()
    {
        var original = EnforcementOrderData.EnforcementOrders[0];
        var resource = GetUpdateResource(original);
        resource.County = null;

        var action = async () =>
        {
            using var repository = new LocalEnforcementOrderRepository(Substitute.For<IAttachmentStore>());
            await repository.UpdateAsync(original.Id, resource);
        };

        await action.Should().ThrowAsync<ArgumentException>();
    }

    [Test]
    public async Task WithMissingId_ThrowsException()
    {
        var original = new EnforcementOrderAdminView(EnforcementOrderData.EnforcementOrders[0]);
        var resource = new EnforcementOrderUpdate(original);
        const int id = -1;

        var action = async () =>
        {
            using var repository = new LocalEnforcementOrderRepository(Substitute.For<IAttachmentStore>());
            await repository.UpdateAsync(id, resource);
        };

        (await action.Should().ThrowAsync<ArgumentException>())
            .WithMessage($"ID ({id}) not found. (Parameter 'resource')")
            .And.ParamName.Should().Be(nameof(resource));
    }

    [Test]
    public async Task FromDeletedOrder_ThrowsException()
    {
        var original = EnforcementOrderData.EnforcementOrders.First(e => e.Deleted);
        var resource = GetUpdateResource(original);

        var action = async () =>
        {
            using var repository = new LocalEnforcementOrderRepository(Substitute.For<IAttachmentStore>());
            await repository.UpdateAsync(original.Id, resource);
        };

        (await action.Should().ThrowAsync<ArgumentException>())
            .WithMessage("A deleted Enforcement Order cannot be modified. (Parameter 'resource')")
            .And.ParamName.Should().Be(nameof(resource));
    }
}
