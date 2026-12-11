using Microsoft.EntityFrameworkCore;

using SportHub.Domain.Admin.Request.Team;
using SportHub.Domain.Admin.Response.Team;

using Zero.Core.Result;
using Zero.Core.Web;
using Zero.Core.Web.Request;

namespace SportHub.Service.Admin;

public class TeamService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<PageList<TeamPageResponse>>> PageAsync(TeamPageRequest request)
    {
        var query = DB.Team.AsNoTracking();

        if (request.Id > 0)
        {
            query = query.Where(x => x.Id == request.Id);
        }

        if (request.LeagueId > 0)
        {
            query = query.Where(x => x.LeagueId == request.LeagueId);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(x => x.Name != null && x.Name.Contains(request.Name));
        }

        if (!string.IsNullOrWhiteSpace(request.Area))
        {
            query = query.Where(x => x.Area != null && x.Area.Contains(request.Area));
        }

        if (!string.IsNullOrWhiteSpace(request.Venue))
        {
            query = query.Where(x => x.Venue != null && x.Venue.Contains(request.Venue));
        }

        var list = await query.OrderByDescending(x => x.CreatedTime)
            .Skip(request.PageSkip)
            .Take(request.PageSize)
            .ToListAsync();
        var count = await query.CountAsync();

        var leagueIdList = list.Select(x => x.LeagueId).Distinct().ToList();
        var leagueList = await DB.League.AsNoTracking().Where(x => leagueIdList.Contains(x.Id)).ToListAsync();

        var result = new PageList<TeamPageResponse>(
            list.Select(x => new TeamPageResponse
            {
                TeamInfo = TeamService.RenderTeamInfo(x),
                LeagueInfo = LeagueService.RenderLeagueInfo(leagueList.FirstOrDefault(l => l.Id == x.LeagueId)),
            }).ToList(),
            request,
            count);

        return Result(result);
    }
}
