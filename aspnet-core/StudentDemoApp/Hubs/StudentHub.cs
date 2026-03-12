using Volo.Abp.AspNetCore.SignalR;

namespace StudentDemoApp.Hubs;

[HubRoute("/studenthub")]
public class StudentHub : AbpHub
{

}
