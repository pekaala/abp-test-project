using Microsoft.EntityFrameworkCore;
using Volo.Abp.DependencyInjection;

namespace StudentDemoApp.Data;

public class StudentDemoAppEFCoreDbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public StudentDemoAppEFCoreDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the StudentDemoAppDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<StudentDemoAppDbContext>()
            .Database
            .MigrateAsync();
    }
}
