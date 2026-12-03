
using Microsoft.AspNetCore.Mvc;

using SportHub.Domain.Cloud.Request.Client;
using SportHub.Service.Cloud;

using Zero.Core.Result;

namespace SportHub.Controller.Cloud;

public class ClientController(ClientService service) : BaseController
{
    [HttpPost("Ping")]
    public Task<SysResult<bool>> PingAsync(PingRequest request)
    {
        return service.PingAsync(request);
    }
}
