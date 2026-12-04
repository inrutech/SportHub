
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

using Task = System.Threading.Tasks.Task;

using SportHub.Domain.Context;

using Zero.Core.Extensions;
using SportHub.Domain.Cloud.Request.Task;

namespace SportHub.Worker.Client
{
    public class SyncWorker(ILogger<SyncWorker> logger, IServiceProvider services) : BaseWorker(logger, services, TimeSpan.FromSeconds(1))
    {

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ProcessAsync(CancellationToken stoppingToken)
        {
            try
            {
                await HandleAsync(stoppingToken);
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
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }

        private async Task<bool> HandleAsync(CancellationToken stoppingToken)
        {
            if (ClientContext.TaskInfo != null)
            {
                return true;
            }
            var request = new GetRequest
            {
                ClientId = ClientContext.ClientId
            };
            var r = await CloudClient.TaskGetAsync(request);
            if (r.OccurError)
            {
                return false;
            }
            _logger.LogCustom($"获取到数据{r.Result.ToJson()}.", LogPath);
            ClientContext.TaskInfo = r.Result.TaskInfo;
            ClientContext.OrderInfo = r.Result.OrderInfo;
            ClientContext.OrderLegList = r.Result.OrderLegList;
            ClientContext.LeagueList = r.Result.LeagueList;
            ClientContext.TeamList = r.Result.TeamList;
            ClientContext.MatchList = r.Result.MatchList;
            return true;
        }

    }
}