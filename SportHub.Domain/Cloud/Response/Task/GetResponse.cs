using SportHub.Domain.Model;

using System.ComponentModel.DataAnnotations;

namespace SportHub.Domain.Cloud.Response.Task;

public class GetResponse
{
    public TaskInfo? TaskInfo { get; set; }
    public OrderInfo? OrderInfo { get; set; }
    public List<OrderLegInfo?> OrderLegList { get; set; }
    public List<LeagueInfo?> LeagueList { get; set; }
    public List<TeamInfo?> TeamList { get; set; }
    public List<MatchInfo?> MatchList { get; set; }
    public PlatformInfo? PlatformInfo { get; set; }
}