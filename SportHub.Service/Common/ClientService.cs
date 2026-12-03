using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Model;

namespace SportHub.Service.Common
{
    public class ClientService(IServiceProvider provider) : BaseService(provider)
    {
        public Task<List<Repository.Model.Client>> CacheGetClientListAsync()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "ClientList");
            return WebCache.Get(key, async () => await DB.Client.AsNoTracking().ToListAsync());
        }

        public void CacheRemoveClientList()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "ClientList");
            WebCache.Remove(key);
        }

        public ClientInfo? RenderClientInfo(Repository.Model.Client? info)
        {
            if (info == null) return null;

            return new ClientInfo
            {
                Id = info.Id,
                HostName = info.HostName,
                CurrentTaskId = info.CurrentTaskId,
                Cpu = info.Cpu,
                Memory = info.Memory,
                Version = info.Version,
                CreatedTime = info.CreatedTime,
                UpdatedTime = info.UpdatedTime,
                Disabled = (info.Flag & (long)CommonCode.Disabled) > 0,
            };
        }
    }
}
