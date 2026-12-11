using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using Task = System.Threading.Tasks.Task;

using Zero.Core.Extensions;

namespace SportHub.Worker.Cloud
{
    public class LeagueWorker(ILogger<LeagueWorker> logger, IServiceProvider services) : BaseWorker(logger, services, TimeSpan.FromSeconds(1))
    {

        /// <summary>
        /// League同步
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ProcessAsync(CancellationToken stoppingToken)
        {
            var succ = false;
            try
            {
                succ = await HandleAsync(stoppingToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogCustom("Concurrency Error.", LogPath);
                _logger.LogFail(ex, "DBError");
            }
            catch (Exception ex)
            {
                _logger.LogCustom("Error.", LogPath);
                _logger.LogFail(ex);
            }
            finally
            {
                if (!succ)
                {
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }

        private async Task<bool> HandleAsync(CancellationToken stoppingToken)
        {
            var result = await ISportClient.LeageGetAsync();
            if (result.OccurError || result.Result?.Data == null)
            {
                return false;
            }

            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var sourceList = result.Result.Data.ToList();
            var sourceIdList = sourceList.Select(x => x.LeagueId).Distinct().ToList();
            var oldList = await DB.League.Where(x => sourceIdList.Contains(x.Id)).ToListAsync(stoppingToken);

            foreach (var item in sourceList)
            {
                var league = oldList.FirstOrDefault(x => x.Id == item.LeagueId);
                if (league == null)
                {
                    league = new Repository.Model.League
                    {
                        Id = item.LeagueId,
                        Flag = 0,
                        CreatedTime = now,
                    };
                    await DB.League.AddAsync(league, stoppingToken);
                }

                league.LeagueCode = item.Type;
                league.Color = item.Color;
                league.Logo = item.Logo;
                league.Name = item.Name;
                league.ShortName = item.ShortName;
                league.SubLeagueName = item.SubLeagueName;
                league.TotalRound = item.TotalRound;
                league.CurrentRound = item.CurrentRound;
                league.CountryCode = item.CountryId;
                league.Country = item.Country;
                league.CountryLogo = item.CountryLogo;
                league.AreaCode = item.AreaId;
                league.UpdatedTime = now;
            }

            await DB.SaveChangesAsync(stoppingToken);
            WebCache.Remove(WebCache.RenderKey(SportHub.Core.Params.APP_KEY, "LeagueList"));
            return true;
        }
    }
}