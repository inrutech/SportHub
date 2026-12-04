using Zero.Core.Web.Request;

namespace SportHub.Domain.Admin.Request.Platform;

public class PlatformPageRequest : PageRequest
{
    public long? Id { get; set; }

    public string? Alias { get; set; }

    public string? SiteLink { get; set; }

    public string? UserName { get; set; }

    public string? Keyword { get; set; }
}
