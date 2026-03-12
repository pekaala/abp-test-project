using StudentDemoApp.Localization;
using Volo.Abp.Application.Services;

namespace StudentDemoApp.Services;

/* Inherit your application services from this class. */
public abstract class StudentDemoAppAppService : ApplicationService
{
    protected StudentDemoAppAppService()
    {
        LocalizationResource = typeof(StudentDemoAppResource);
    }
}