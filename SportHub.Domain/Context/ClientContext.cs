using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

using SportHub.Domain.Model;

using System.Diagnostics;

using Zero.Core.Attribute;

namespace SportHub.Domain.Context;

[Inject(OptionsLifetime = ServiceLifetime.Singleton)]
public class ClientContext
{
    public long ClientId { get; set; }

    public PerformanceCounter Counter { get; set; }

    public IPlaywright? Playwright { get; set; }

    public IBrowser? EdgeBrowser { get; set; }

    public TaskInfo? TaskInfo { get; set; }
    public OrderInfo? OrderInfo { get; set; }
    public List<OrderLegInfo?> OrderLegList { get; set; }
    public List<LeagueInfo?> LeagueList { get; set; }
    public List<TeamInfo?> TeamList { get; set; }
    public List<MatchInfo?> MatchList { get; set; }

    public bool IsConnected { get; set; }
}
