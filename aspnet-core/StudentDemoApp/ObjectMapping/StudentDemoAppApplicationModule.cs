using System;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace StudentDemoApp.ObjectMapping;

[DependsOn(typeof(AbpAutoMapperModule))]
public class StudentDemoAppApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<StudentDemoAppApplicationModule>();
        });
    }
}
