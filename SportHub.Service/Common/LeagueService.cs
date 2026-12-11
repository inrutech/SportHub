using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Model;
using SportHub.Repository.Model;

using Microsoft.EntityFrameworkCore;

using Zero.Core.Extensions;

namespace SportHub.Service.Common
{
    public class LeagueService(IServiceProvider provider) : BaseService(provider)
    {
        public Task<List<Repository.Model.League>> CacheGetLeagueListAsync()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "LeagueList");
            return WebCache.Get(key, async () => await DB.League.AsNoTracking().ToListAsync());
        }

        public void CacheRemoveLeagueList()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "LeagueList");
            WebCache.Remove(key);
        }

        public LeagueInfo? RenderLeagueInfo(Repository.Model.League? info)
        {
            if (info == null) return null;

            return new LeagueInfo
            {
                Id = info.Id,
                LeagueCode = (info.LeagueCode ?? 0).ToEnum(LeagueCode.None),
                Color = info.Color,
                Logo = info.Logo,
                Name = info.Name,
                ShortName = info.ShortName,
                SubLeagueName = info.SubLeagueName,
                TotalRound = info.TotalRound,
                CurrentRound = info.CurrentRound,
                CountryCode = info.CountryCode,
                Country = info.Country,
                CountryLogo = info.CountryLogo,
                AreaCode = info.AreaCode,
                CreatedTime = info.CreatedTime,
                UpdatedTime = info.UpdatedTime,
                Disabled = (info.Flag & (long)CommonCode.Disabled) > 0,
            };
        }
    }
}
