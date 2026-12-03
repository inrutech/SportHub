using Microsoft.AspNetCore.Mvc;

using SportHub.Domain.Cloud.Request.Task;
using SportHub.Domain.Cloud.Response.Task;
using SportHub.Filter;
using SportHub.Service.Cloud;

using Zero.Core.Result;
using Zero.Core.Web.Request;

namespace SportHub.Controller.Cloud;

public class TaskController(TaskService service) : BaseController
{
    [HttpGet("Get")]
    public Task<SysResult<GetResponse>> GetAsync([FromQuery] GetRequest request)
    {
        return service.GetAsync(request);
    }

}