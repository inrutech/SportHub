using Zero.Core.Web.Request;

namespace SportHub.Domain.Admin.Request.League;

public class LeaguePageRequest : PageRequest
{
    public long? Id { get; set; }

    public string? Name { get; set; }

    public string? ShortName { get; set; }

    public long? LeagueCode { get; set; }

    public long? CountryCode { get; set; }

    public long? AreaCode { get; set; }
}
