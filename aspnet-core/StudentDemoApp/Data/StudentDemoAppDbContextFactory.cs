using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentDemoApp.Data;

public class StudentDemoAppDbContextFactory : IDesignTimeDbContextFactory<StudentDemoAppDbContext>
{
    public StudentDemoAppDbContext CreateDbContext(string[] args)
    {
        StudentDemoAppEfCoreEntityExtensionMappings.Configure();

        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<StudentDemoAppDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));

        return new StudentDemoAppDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
