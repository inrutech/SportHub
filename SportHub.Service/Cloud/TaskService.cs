using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Cloud.Request;
using SportHub.Domain.Cloud.Request.Task;
using SportHub.Domain.Cloud.Response.Task;
using SportHub.Domain.Model;

using Zero.Core.Result;

namespace SportHub.Service.Cloud;

public class TaskService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<GetResponse>> GetAsync(GetRequest request)
    {
        GetResponse? r = null;
        var task = await DB.Task.FirstOrDefaultAsync(x => x.ClientId == request.ClientId && x.ProcessCode == (long)ProcessCode.Queued);

        if (task == null)
        {
            return Result(r, ErrorCode.SYS_RESOURCE_NOT_FOUND);
        }
        var order = await DB.Order.FindAsync(task.OrderId);
        var platform = await DB.Platform.FindAsync(task.PlatformId);
        var legList = await DB.OrderLeg.AsNoTracking().Where(x => task.OrderLegIdList.Contains(x.Id)).ToListAsync();
        var leagueIdList = legList.Select(x => x.LeagueId).Distinct().ToList();
        var teamIdList = legList.SelectMany(x => new long?[] { x.HomeTeamId, x.AwayTeamId }).Distinct().ToList();
        var matchIdList = legList.Select(x => x.MatchId).Distinct().ToList();

        var leagueList = await DB.League.Where(x => leagueIdList.Contains(x.Id)).ToListAsync();
        var teamList = await DB.Team.Where(x => teamIdList.Contains(x.Id)).ToListAsync();
        var matchList = await DB.Match.Where(x => matchIdList.Contains(x.Id)).ToListAsync();
        r = new GetResponse
        {
            TaskInfo = TaskService.RenderTaskInfo(task),
            PlatformInfo = PlatformService.RenderPlatformInfo(platform),
            OrderInfo = OrderService.RenderOrderInfo(order),
            OrderLegList = legList.Where(l => task.OrderLegIdList.Contains(l.Id)).Select(OrderLegService.RenderOrderLegInfo).ToList(),
            LeagueList = leagueList.Select(LeagueService.RenderLeagueInfo).ToList(),
            TeamList = teamList.Select(TeamService.RenderTeamInfo).ToList(),
            MatchList = matchList.Select(MatchService.RenderMatchInfo).ToList(),
        };
        return Result(r);
    }
}