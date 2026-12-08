using Enfo.Domain.Attachments;
using Enfo.Domain.EnforcementOrders.Repositories;
using Enfo.Domain.EpdContacts.Repositories;
using Enfo.Domain.LegalAuthorities.Repositories;
using Enfo.EfRepository.Contexts;
using Enfo.EfRepository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace EfRepositoryTests.Helpers;

public sealed class RepositoryHelper(DbContextOptions<EnfoDbContext> options) : IDisposable, IAsyncDisposable
{
    public EnfoDbContext Context { get; } = new(options, null);

    public static async Task<RepositoryHelper> CreateRepositoryHelperAsync()
    {
        var optionsBuilder = new DbContextOptionsBuilder<EnfoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .UseAsyncSeeding((context, _, token) => context.SeedAllDataAsync(token))
            .LogTo(Console.WriteLine, events: [RelationalEventId.CommandExecuted])
            .EnableDetailedErrors().EnableSensitiveDataLogging();

        var helper = new RepositoryHelper(optionsBuilder.Options);
        await helper.Context.Database.EnsureDeletedAsync();
        await helper.Context.Database.EnsureCreatedAsync();
        return helper;
    }

    public void ClearChangeTracker() => Context.ChangeTracker.Clear();

    public ILegalAuthorityRepository GetLegalAuthorityRepository() => new LegalAuthorityRepository(Context);

    public IEpdContactRepository GetEpdContactRepository() => new EpdContactRepository(Context);

    public IEnforcementOrderRepository GetEnforcementOrderRepository() =>
        new EnforcementOrderRepository(Context, Substitute.For<IAttachmentStore>(),
            Substitute.For<ILogger<EnforcementOrderRepository>>());

    public void Dispose() => Context.Dispose();

    public async ValueTask DisposeAsync() => await Context.DisposeAsync();
}
