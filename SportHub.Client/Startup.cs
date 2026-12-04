using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using SportHub.Worker.Client;

using Zero.Core.Extensions;

namespace SportHub.Client;

public static class Startup
{
    public static void ConfigureServices(HostApplicationBuilder builder)
    {
        builder.Services.AddLogging();
        builder.Services.AddMemoryCache();
        builder.Services.AddHttpClient();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddZeroNetCoreAssembly();
        builder.Services.AddAssembly("SportHub.Domain");

        builder.Services.AddHostedService<InitWorker>();
        builder.Services.AddHostedService<PingWorker>();
        builder.Services.AddHostedService<SyncWorker>();
        builder.Services.AddHostedService<TaskWorker>();

    }
}