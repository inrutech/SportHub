using Zero.Core.Web.Request;

namespace SportHub.Domain.Admin.Request.Team;

public class TeamPageRequest : PageRequest
{
    public long? Id { get; set; }

    public long? LeagueId { get; set; }

    public string? Name { get; set; }

    public string? Area { get; set; }

    public string? Venue { get; set; }
}
