using SportHub.Domain.Model;

namespace SportHub.Domain.Admin.Response.Client;

public class ClientPageResponse
{
    public ClientInfo? ClientInfo { get; set; }

    public TaskInfo? CurrentTaskInfo { get; set; }
}
