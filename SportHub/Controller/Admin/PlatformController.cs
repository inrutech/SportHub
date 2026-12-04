using Microsoft.AspNetCore.Mvc;

using SportHub.Domain.Admin.Request.Platform;
using SportHub.Domain.Admin.Response.Platform;
using SportHub.Filter;
using SportHub.Service.Admin;

using Zero.Core.Result;
using Zero.Core.Web;
using Zero.Core.Web.Request;

namespace SportHub.Controller.Admin;

public class PlatformController(PlatformService service) : BaseController
{
    [AdminValid]
    [HttpGet("Page")]
    public Task<SysResult<PageList<PlatformPageResponse>>> PageAsync([FromQuery] PlatformPageRequest request)
    {
        return service.PageAsync(request);
    }

    [AdminValid]
    [HttpPost("Set")]
    public Task<SysResult<bool>> SetAsync(SetRequest request)
    {
        return service.SetAsync(request);
    }
}
