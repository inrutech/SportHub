using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Cloud.Request.Client;
using SportHub.Domain.Model;

using Zero.Core.Result;

namespace SportHub.Service.Cloud;

public class ClientService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<bool>> PingAsync(PingRequest request)
    {
        var client = await DB.Client.FindAsync(request.ClientId);
        if (client == null)
        {
            client = new Repository.Model.Client
            {
                Id = request.ClientId ?? 0,
                Flag = 0,
                CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            };
            await DB.Client.AddAsync(client);
        }

        client.HostName = request.HostName;
        client.Cpu = request.Cpu;
        client.Memory = request.Memory;
        client.Version = request.Version.ToString();
        client.CurrentTaskId = request.CurrentTaskId;
        client.UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await DB.SaveChangesAsync();

        return Result(true);
    }
}