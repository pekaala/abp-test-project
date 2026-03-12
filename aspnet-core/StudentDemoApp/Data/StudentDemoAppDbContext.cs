using Microsoft.EntityFrameworkCore;
using StudentDemoApp.Entities;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace StudentDemoApp.Data;

public class StudentDemoAppDbContext : AbpDbContext<StudentDemoAppDbContext>
{
    public StudentDemoAppDbContext(DbContextOptions<StudentDemoAppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own entities here */

        builder.Entity<Department>(b =>
       {
           b.ToTable("Departments");
           b.ConfigureByConvention();
           b.Property(x => x.Name).IsRequired();
           b.Property(x => x.Capacity).IsRequired();
       });

        builder.Entity<Student>(b =>
       {
           b.ToTable("Students");
           b.ConfigureByConvention();

           b.Property(x => x.FirstName).IsRequired();
           b.Property(x => x.LastName).IsRequired();
           b.Property(x => x.IdentityNumber).IsRequired();

           b.HasOne(s => s.Department)
            .WithMany(d => d.Students)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
       });
    }
}
