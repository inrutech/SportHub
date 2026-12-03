
using SportHub.Domain.Cloud.Request.Client;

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
    public Task<SysResult<bool>> PingAsync(PingRequest request)
    {
        return PostAsync<bool>("/Client/Ping", payload: request.ToJson());
    }
}