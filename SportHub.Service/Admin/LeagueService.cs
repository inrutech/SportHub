using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Admin.Request.League;
using SportHub.Domain.Admin.Response.League;
using SportHub.Repository.Model;

using Zero.Core.Result;
using Zero.Core.Web;
using Zero.Core.Web.Request;

namespace SportHub.Service.Admin;

public class LeagueService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<PageList<LeaguePageResponse>>> PageAsync(LeaguePageRequest request)
    {
        var query = DB.League.AsNoTracking();

        if (request.Id > 0)
        {
            query = query.Where(x => x.Id == request.Id);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(x => x.Name != null && x.Name.Contains(request.Name));
        }

        if (!string.IsNullOrWhiteSpace(request.ShortName))
        {
            query = query.Where(x => x.ShortName != null && x.ShortName.Contains(request.ShortName));
        }

        if (request.LeagueCode > 0)
        {
            query = query.Where(x => x.LeagueCode == request.LeagueCode);
        }

        if (request.CountryCode > 0)
        {
            query = query.Where(x => x.CountryCode == request.CountryCode);
        }

        if (request.AreaCode > 0)
        {
            query = query.Where(x => x.AreaCode == request.AreaCode);
        }

        var list = await query.OrderByDescending(x => x.CreatedTime)
            .Skip(request.PageSkip)
            .Take(request.PageSize)
            .ToListAsync();
        var count = await query.CountAsync();

        var result = new PageList<LeaguePageResponse>(
            list.Select(x => new LeaguePageResponse
            {
                LeagueInfo = base.LeagueService.RenderLeagueInfo(x),
            }).ToList(),
            request,
            count);

        return Result(result);
    }

    // public async Task<SysResult<bool>> SyncLeagueAsync()
    // {
    //     var token = await ConfigService.GetValueAsync(GlobalHash.LoginToken);
    //     var leagueListResult = await IMClient.GetLeagueListAsync(token);
    //     if (leagueListResult.OccurError || leagueListResult.Result?.Code != 200)
    //     {
    //         return Result(false, ErrorCode.SYS_FAIL, $"同步失败：IM 请求失败。{leagueListResult.ErrorDesc}");
    //     }

    //     var leagueList = leagueListResult.Result.ListData.Select(x => new League
    //     {
    //         Id = x.Id,
    //         LeagueCode = x.Type switch
    //         {
    //             1 => (long)LeagueCode.LEAGUE,
    //             2 => (long)LeagueCode.CUP,
    //             _ => (long)LeagueCode.None
    //         },
    //         Color = x.Color,
    //         Logo = x.LeagueLogo,
    //         Name = x.NameChs,
    //         ShortName = x.NameChsShort,
    //         SubLeagueName = x.NameCht,
    //         TotalRound = long.TryParse(x.SumRound, out var totalRound) ? totalRound : null,
    //         CurrentRound = long.TryParse(x.CurrRound, out var currentRound) ? currentRound : null,
    //         CountryCode = x.CountryId,
    //         Country = x.CountryCn,
    //         CountryLogo = x.CountryLogo,
    //         AreaCode = x.AreaId,
    //         Flag = 0,
    //         CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
    //         UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
    //     }).ToList();

    //     var leagueOldList = await DB.League.ToListAsync();
    //     foreach (var item in leagueList)
    //     {
    //         var league = leagueOldList.FirstOrDefault(x => x.Id == item.Id);
    //         if (league == null)
    //         {
    //             league = new League
    //             {
    //                 Id = item.Id,
    //                 Flag = 0,
    //                 CreatedTime = item.CreatedTime
    //             };
    //             await DB.League.AddAsync(league);
    //         }

    //         league.LeagueCode = item.LeagueCode;
    //         league.Color = item.Color;
    //         league.Logo = item.Logo;
    //         league.Name = item.Name;
    //         league.ShortName = item.ShortName;
    //         league.SubLeagueName = item.SubLeagueName;
    //         league.TotalRound = item.TotalRound;
    //         league.CurrentRound = item.CurrentRound;
    //         league.CountryCode = item.CountryCode;
    //         league.Country = item.Country;
    //         league.CountryLogo = item.CountryLogo;
    //         league.AreaCode = item.AreaCode;
    //         league.UpdatedTime = item.UpdatedTime;
    //     }

    //     await DB.SaveChangesAsync();
    //     LeagueService.CacheRemoveLeagueList();
    //     return Result(true);
    // }
}