using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Model;

namespace SportHub.Service.Common
{
    public class PlatformService(IServiceProvider provider) : BaseService(provider)
    {
        public Task<List<Repository.Model.Platform>> CacheGetPlatformListAsync()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "PlatformList");
            return WebCache.Get(key, async () => await DB.Platform.AsNoTracking().ToListAsync());
        }

        public void CacheRemovePlatformList()
        {
            var key = WebCache.RenderKey(Params.APP_KEY, "PlatformList");
            WebCache.Remove(key);
        }

        public PlatformInfo? RenderPlatformInfo(Repository.Model.Platform? info)
        {
            if (info == null) return null;

            return new PlatformInfo
            {
                Id = info.Id,
                Alias = info.Alias,
                SiteLink = info.SiteLink,
                UserName = info.UserName,
                Password = info.Password,
                Keyword = info.Keyword,
                CreatedTime = info.CreatedTime,
                UpdatedTime = info.UpdatedTime,
                Disabled = (info.Flag & (long)CommonCode.Disabled) > 0,
            };
        }
    }
}
