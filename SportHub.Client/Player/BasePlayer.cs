using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

using SportHub.Domain.Client.Cloud;
using SportHub.Domain.Context;

using Zero.Core.Attribute;
using Zero.Core.Extensions;

namespace SportHub.Client.Player
{
    [Inject]
    public class BasePlayer
    {
        private IServiceProvider _serviceProvider;

        public BasePlayer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IBrowserContext BrowserContext { get; set; }

        public IPage Page { get; set; }


        public ILogger<BasePlayer> Logger => _serviceProvider.GetService<ILogger<BasePlayer>>()!;

        public ClientContext ClientContext => _serviceProvider.GetService<ClientContext>()!;

        public CloudClient CloudClient => _serviceProvider.GetService<CloudClient>()!;


        protected System.Timers.Timer _timer = null;

        protected virtual async Task LoadedAsync(Uri uri) { await Task.CompletedTask; }
        protected virtual async Task NavigatedAsync(Uri uri) { await Task.CompletedTask; }
        protected virtual async Task ResponseAsync(Uri uri, IResponse e) { await Task.CompletedTask; }
        protected virtual async Task DownloadAsync(object? sender, IDownload e) { await Task.CompletedTask; }
        protected virtual async Task TimerElapsedAsync() { await Task.CompletedTask; }

        public virtual async Task RenderBrowserContextAsync()
        {
            var options = new BrowserNewContextOptions
            {
                ViewportSize = new()
                {
                    Width = 1920,
                    Height = 1080
                },
                ScreenSize = new()
                {
                    Width = 1920,
                    Height = 1080
                }
            };
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"storage/{ClientContext.TaskInfo.PlatformId}");
            if (File.Exists(path))
            {
                options.StorageStatePath = path;
            }
            BrowserContext = await ClientContext.EdgeBrowser.NewContextAsync(options);
            BrowserContext.SetDefaultTimeout(120000); //失效时间
            Page = await BrowserContext.NewPageAsync();
            //var abortList = new List<string>
            //        {
            //            "image",
            //            "audio",
            //            "video"
            //        };
            //await Page.RouteAsync("**/*", async x =>
            //{
            //    var headers = await x.Request.AllHeadersAsync();
            //    var accept = headers.GetValueOrDefault("accept");
            //    if (!accept.IsNullOrEmpty() && abortList.Any(x => accept!.StartsWith(x, StringComparison.OrdinalIgnoreCase)))
            //    {
            //        await x.AbortAsync();
            //    }
            //    else
            //    {
            //        await x.ContinueAsync();
            //    }
            //});
            Page.DOMContentLoaded += Page_DOMContentLoaded;
            Page.Dialog += Page_Dialog;
            Page.Response += Page_Response;
            Page.Download += Page_Download;
            Page.Close += Page_Close;
            Page.FrameNavigated += Page_FrameNavigated;
        }

        protected async void Page_FrameNavigated(object? sender, IFrame e)
        {
            try
            {
                //await e.WaitForLoadStateAsync(LoadState.NetworkIdle);
                var uri = new Uri(e.Url);
                if (uri.AbsolutePath.Equals("blank", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                await NavigatedAsync(uri);

            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
        }

        protected async void Page_Dialog(object? sender, IDialog e)
        {
            await e.DismissAsync();
        }

        protected async void Page_Download(object? sender, IDownload e)
        {
            try
            {
                await DownloadAsync(sender, e);
                await e.CancelAsync();
            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
        }

        protected async void Page_DOMContentLoaded(object? sender, IPage e)
        {
            try
            {
                //await e.WaitForLoadStateAsync(LoadState.NetworkIdle);
                var uri = new Uri(e.Url);
                if (uri.AbsolutePath.Equals("blank", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                await LoadedAsync(uri);

            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
        }

        protected async void Page_Close(object? sender, IPage e)
        {
            try
            {
                _timer?.Close();
                await e.Context.CloseAsync();
            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
        }

        protected async void Page_Response(object? sender, IResponse e)
        {
            try
            {
                if (e.Status != 200)
                {
                    return;
                }

                var uri = new Uri(e.Url);

                await ResponseAsync(uri, e);
            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
        }

        protected async void Timer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                await TimerElapsedAsync();
            }
            catch (Exception ex)
            {
                Logger.LogFail(ex);
            }
            finally
            {
                _timer.Start();
            }
        }

        protected async Task<ILocator?> GetLocatorAsync(string selector)
        {
            var locator = Page.Locator(selector);
            var count = await locator.CountAsync();
            if (count == 0)
            {
                return default;
            }
            return locator;
        }

        protected async Task<ILocator?> GetLocatorAsync(IFrameLocator frame, string selector)
        {
            var locator = frame.Locator(selector);
            var count = await locator.CountAsync();
            if (count == 0)
            {
                return default;
            }
            return locator;
        }

        protected async Task<ILocator?> GetLocatorAsync(IPage page, string selector)
        {
            var locator = page.Locator(selector);
            var count = await locator.CountAsync();
            if (count == 0)
            {
                return default;
            }
            return locator;
        }

        protected async Task<ILocator?> GetLocatorAsync(ILocator root, string selector)
        {
            var locator = root.Locator(selector);
            var count = await locator.CountAsync();
            if (count == 0)
            {
                return default;
            }
            return locator;
        }

    }
}

