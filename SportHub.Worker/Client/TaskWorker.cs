
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

using Task = System.Threading.Tasks.Task;

using SportHub.Domain.Context;

using Zero.Core.Extensions;
using SportHub.Domain.Cloud.Request.Task;

namespace SportHub.Worker.Client
{
    public class TaskWorker(ILogger<TaskWorker> logger, IServiceProvider services) : BaseWorker(logger, services, TimeSpan.FromSeconds(1))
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
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        private async Task HandleAsync(CancellationToken stoppingToken)
        {
            if (ClientContext.EdgeBrowser == null)
            {
                return;
            }
            if (ClientContext.TaskInfo == null)
            {
                return;
            }

            _logger.LogCustom($"{ClientContext.TaskInfo.Id}创建启动.", LogPath);

            _logger.LogCustom($"{ClientContext.TaskInfo.Id}创建完成.", LogPath);
        }

        // private ContextClient? GetContextClient(string? bankName, SourceCode? accountCode)
        // {
        //     var scope = _services.CreateAsyncScope();
        //     switch (bankName, accountCode)
        //     {
        //         case ("IOB", AccountCode.Corporate):
        //             return scope.ServiceProvider.GetService<IOBCorporateClient>();


        //     }
        //     return null;
        // }
    }
}