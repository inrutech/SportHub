using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using System.Net;
using System.Text;

using Zero.Core.Attribute;
using Zero.Core.Extensions;
using Zero.Core.Inject;
using Zero.Core.Result;

namespace SportHub.Domain.Client.Cloud;

[Inject]
public partial class CloudClient(IServiceProvider service)
{
    protected string _logPath = $"Client/{nameof(CloudClient)}";
    protected IServiceProvider _service = service;

    protected ILogger<CloudClient> Logger => _service.GetService<ILogger<CloudClient>>()!;

    protected IHttpClientFactory HttpClientFactory => _service.GetService<IHttpClientFactory>()!;

    protected WebConfig WebConfig => _service.GetService<WebConfig>()!;

    public CloudConfig CloudConfig => WebConfig.Get<CloudConfig>("CloudConfig");

    private HttpClient CreateHttpClient()
    {
        HttpClient client = HttpClientFactory.CreateClient();

        client.DefaultRequestHeaders.Add("authorization", CloudConfig.SecretKey);

        return client;
    }

    private SysResult<T> ErrorResult<T>()
    {
        return new SysResult<T> { Code = ErrorCode.SYS_FAIL, Result = default };
    }

    /// <summary>
    /// 设备名ͽ请求的첽请求
    /// </summary>
    /// <typeparam name="T">请求设置</typeparam>
    /// <param name="message">HTTP 响应消息</param>
    /// <returns>设置ͽ数</returns>
    protected virtual async Task<SysResult<T>> ResultAsync<T>(HttpResponseMessage message)
    {
        string r = await message.Content.ReadAsStringAsync();
        Logger?.LogCustom($"result:{r}", _logPath);
        if (message.StatusCode != HttpStatusCode.OK)
        {
            return new SysResult<T>
            {
                Code = ErrorCode.SYS_FAIL,
                ErrorDesc = message.StatusCode.ToString(),
                Result = default
            };
        }

        return r.DeserializeJson<SysResult<T>>();
    }

    /// <summary>
    /// GET 请求
    /// </summary>
    /// <typeparam name="T">请求请求</typeparam>
    /// <param name="url">请求 URL</param>
    /// <returns>设备名</returns>
    public async Task<SysResult<T>> GetAsync<T>(string action, Dictionary<string, object?>? args = null)
    {
        try
        {
            if (action.IsNullOrEmpty())
            {
                return ErrorResult<T>();
            }

            var url = RenderUrl(action, args);
            HttpClient client = CreateHttpClient();
            HttpResponseMessage result = await client.GetAsync(url);
            Logger?.LogCustom($"url:{url}", _logPath);
            return await ResultAsync<T>(result);
        }
        catch (Exception ex)
        {
            Logger?.LogFail(ex);
            return ErrorResult<T>();
        }
    }

    /// <summary>
    /// POST 设置󣨷数ط数ͽ请求
    /// </summary>
    /// <typeparam name="T">请求请求</typeparam>
    /// <param name="url">请求 URL</param>
    /// <param name="args">请求设置</param>
    /// <returns>设备名</returns>
    public async Task<SysResult<T>> PostAsync<T>(string action, Dictionary<string, object?>? args = null, string? payload = null)
    {
        try
        {
            if (action.IsNullOrEmpty())
            {
                return ErrorResult<T>();
            }

            var url = RenderUrl(action, args);

            HttpClient client = CreateHttpClient();

            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            HttpResponseMessage result = await client.PostAsync(url, content);
            Logger?.LogCustom($"url:{url}\r\ncontent:{payload}", _logPath);
            return await ResultAsync<T>(result);
        }
        catch (Exception ex)
        {
            Logger?.LogFail(ex);
            return ErrorResult<T>();
        }
    }

    protected string RenderUrl(string action, Dictionary<string, object?>? args = null)
    {
        var url = $"{CloudConfig.Sechema}://{CloudConfig.Domain}/api/cloud{action}";
        if (args?.Count > 0)
        {
            var query = string.Join("&", args.Where(a => a.Value != null).Select(a => $"{a.Key}={Uri.EscapeDataString(a.Value?.ToString() ?? string.Empty)}"));
            if (action.Contains('?'))
            {
                url += "&" + query;
            }
            else
            {
                url += "?" + query;
            }
        }
        return url;
    }
}
