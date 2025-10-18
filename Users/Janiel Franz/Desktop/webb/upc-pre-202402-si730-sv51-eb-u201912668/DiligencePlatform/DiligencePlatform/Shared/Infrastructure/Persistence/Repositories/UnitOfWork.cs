using DiligencePlatform.Shared.Domain.Repositories;
using DiligencePlatform.Shared.Infrastructure.Persistence.Configuration;

namespace DiligencePlatform.Shared.Infrastructure.Persistence.Repositories;
/// <summary>
/// Unit of work for the application.
/// </summary>
/// <remarks>
/// This class is used to save changes to the database context.
/// It implements the IUnitOfWork interface.
/// </remarks>
/// <param name="context">
/// The database context for the application
/// </param>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    // inheritedDoc
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
}