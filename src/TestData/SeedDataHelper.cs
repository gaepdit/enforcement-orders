using Enfo.Domain.EnforcementOrders.Entities;
using Enfo.Domain.EpdContacts.Entities;
using Enfo.Domain.LegalAuthorities.Entities;
using Enfo.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EnfoTests.TestData;

public static class SeedDataHelper
{
    private const string SqlServerProvider = "Microsoft.EntityFrameworkCore.SqlServer";

    public static async Task SeedAllDataAsync(this DbContext context, CancellationToken token = default)
    {
        context.Set<ApplicationUser>().AddRange(UserData.GetUsers);
        context.Set<IdentityRole<Guid>>().AddRange(UserData.GetRoles);
        await context.SaveChangesAsync(token);

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync(token);
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT LegalAuthorities ON", token);
        }

        context.Set<LegalAuthority>().AddRange(LegalAuthorityData.LegalAuthorities);
        await context.SaveChangesAsync(token);

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT LegalAuthorities OFF", token);
            await context.Database.CommitTransactionAsync(token);
        }

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync(token);
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT EpdContacts ON", token);
        }

        context.Set<EpdContact>().AddRange(EpdContactData.EpdContacts);
        await context.SaveChangesAsync(token);

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT EpdContacts OFF", token);
            await context.Database.CommitTransactionAsync(token);
        }

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync(token);
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT EnforcementOrders ON", token);
        }

        context.Set<EnforcementOrder>().AddRange(EnforcementOrderData.GetEnforcementOrdersIncludeAttachments());
        await context.SaveChangesAsync(token);

        if (context.Database.ProviderName == SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT EnforcementOrders OFF", token);
            await context.Database.CommitTransactionAsync(token);
        }
    }
}
