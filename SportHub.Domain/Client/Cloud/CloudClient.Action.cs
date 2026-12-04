
using SportHub.Domain.Cloud.Request.Client;
using SportHub.Domain.Cloud.Request.Task;
using SportHub.Domain.Cloud.Response.Task;

using Zero.Core.Extensions;
using Zero.Core.Result;

namespace SportHub.Domain.Client.Cloud;

public partial class CloudClient
{
    /// <summary>
    /// ping
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public Task<SysResult<bool>> ClientPingAsync(PingRequest request)
    {
        return PostAsync<bool>("/Client/Ping", payload: request.ToJson());
    }

    /// <summary>
    /// get task
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public Task<SysResult<GetResponse>> TaskGetAsync(GetRequest request)
    {
        var args = new Dictionary<string, object?>
        {
            { "clientId", request.ClientId }
        };
        return GetAsync<GetResponse>("/Task/Get", args);
    }
}