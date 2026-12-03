using Zero.Core.Web.Request;

namespace SportHub.Domain.Admin.Request.Client;

public class ClientPageRequest : PageRequest
{
    public long? Id { get; set; }

    public string? HostName { get; set; }

    public long? CurrentTaskId { get; set; }

    public string? Version { get; set; }
}
