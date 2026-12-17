using Microsoft.AspNetCore.SignalR;

namespace ForumApp.Hubs;

public class ProjectHub : Hub
{
    public async Task NotifyTaskChanged(string projectName, string taskTitle, string status)
    {
        await Clients.All.SendAsync("TaskChanged", projectName, taskTitle, status);
    }
}