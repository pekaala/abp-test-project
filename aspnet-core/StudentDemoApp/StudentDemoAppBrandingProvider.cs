using Microsoft.Extensions.Localization;
using StudentDemoApp.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace StudentDemoApp;

[Dependency(ReplaceServices = true)]
public class StudentDemoAppBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<StudentDemoAppResource> _localizer;

    public StudentDemoAppBrandingProvider(IStringLocalizer<StudentDemoAppResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
