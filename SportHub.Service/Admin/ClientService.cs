using Microsoft.EntityFrameworkCore;

using SportHub.Domain.Admin.Request.Client;
using SportHub.Domain.Admin.Response.Client;

using Zero.Core.Result;
using Zero.Core.Web;
using Zero.Core.Web.Request;

namespace SportHub.Service.Admin;

public class ClientService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<PageList<ClientPageResponse>>> PageAsync(ClientPageRequest request)
    {
        var query = DB.Client.AsNoTracking();

        if (request.Id > 0)
        {
            query = query.Where(x => x.Id == request.Id);
        }

        if (!string.IsNullOrWhiteSpace(request.HostName))
        {
            query = query.Where(x => x.HostName != null && x.HostName.Contains(request.HostName));
        }

        if (request.CurrentTaskId > 0)
        {
            query = query.Where(x => x.CurrentTaskId == request.CurrentTaskId);
        }

        if (!string.IsNullOrWhiteSpace(request.Version))
        {
            query = query.Where(x => x.Version != null && x.Version.Contains(request.Version));
        }

        var list = await query.OrderByDescending(x => x.CreatedTime)
            .Skip(request.PageSkip)
            .Take(request.PageSize)
            .ToListAsync();
        var count = await query.CountAsync();

        var taskIdList = list.Where(x => x.CurrentTaskId.HasValue).Select(x => x.CurrentTaskId!.Value).Distinct().ToList();
        var taskList = await DB.Task.AsNoTracking().Where(x => taskIdList.Contains(x.Id)).ToListAsync();

        var result = new PageList<ClientPageResponse>(
            list.Select(x => new ClientPageResponse
            {
                ClientInfo = ClientService.RenderClientInfo(x),
                CurrentTaskInfo = TaskService.RenderTaskInfo(taskList.FirstOrDefault(t => t.Id == x.CurrentTaskId)),
            }).ToList(),
            request,
            count);

        return Result(result);
    }
}
