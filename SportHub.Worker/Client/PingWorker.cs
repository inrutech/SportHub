using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using SportHub.Core.Helper;
using SportHub.Domain.Cloud.Request.Client;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Zero.Core.Extensions;
using Zero.Core.Util;

namespace SportHub.Worker.Client
{
    public class PingWorker(ILogger<PingWorker> logger, IServiceProvider services) : BaseWorker(logger, services, TimeSpan.FromSeconds(8))
    {

        protected override async Task ProcessAsync(CancellationToken stoppingToken)
        {
            try
            {
                await HandleAsync(stoppingToken);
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
            if (ClientContext.ClientId == 0)
            {
                return;
            }
            var counter = new PerformanceCounter("Processor", "% Processor Time", "_Total") { MachineName = "." };
            //var payeeIdList = NodeContext.PayeeContextArray.Values.Where(x => x.LoginCode == LoginCode.SUCCESS).Select(x => x.PayeeId).ToList();
            var cpu = counter.NextValue();
            var cpuUsed = Math.Round(cpu, 2);
            var memoryInfo = MemoryHelper.GetMemoryInfo();
            var memoryUsed = Math.Round(memoryInfo.used * 100M / memoryInfo.total, 2);
            var assembly = Assembly.GetExecutingAssembly();
            var request = new PingRequest
            {
                Cpu = cpuUsed.ToDecimal(),
                Memory = memoryUsed.ToDecimal(),
                ClientId = ClientContext.ClientId,
                Version = assembly.GetName().Version,
                HostName = Dns.GetHostName(),
                CurrentTaskId = ClientContext.CurrentTaskId
            };
            var r = await CloudClient.PingAsync(request);
            if (r.OccurError)
            {
                ClientContext.IsConnected = false;
                _logger.LogCustom($"连接失败.", LogPath);
            }
            else
            {
                ClientContext.IsConnected = true;
            }
        }
    }
}
