using Microsoft.EntityFrameworkCore;

using SportHub.Core;
using SportHub.Domain.Admin.Request.Platform;
using SportHub.Domain.Admin.Response.Platform;

using System.Security.Cryptography;

using Zero.Core.Result;
using Zero.Core.Util;
using Zero.Core.Web;
using Zero.Core.Web.Request;

namespace SportHub.Service.Admin;

public class PlatformService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<PageList<PlatformPageResponse>>> PageAsync(PlatformPageRequest request)
    {
        var query = DB.Platform.AsNoTracking();

        if (request.Id > 0)
        {
            query = query.Where(x => x.Id == request.Id);
        }

        if (!string.IsNullOrWhiteSpace(request.Alias))
        {
            query = query.Where(x => x.Alias != null && x.Alias.Contains(request.Alias));
        }

        if (!string.IsNullOrWhiteSpace(request.SiteLink))
        {
            query = query.Where(x => x.SiteLink != null && x.SiteLink.Contains(request.SiteLink));
        }

        if (!string.IsNullOrWhiteSpace(request.UserName))
        {
            query = query.Where(x => x.UserName != null && x.UserName.Contains(request.UserName));
        }

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query = query.Where(x => x.Keyword != null && x.Keyword.Contains(request.Keyword));
        }

        var list = await query.OrderByDescending(x => x.CreatedTime)
            .Skip(request.PageSkip)
            .Take(request.PageSize)
            .ToListAsync();
        var count = await query.CountAsync();

        var result = new PageList<PlatformPageResponse>(
            list.Select(x => new PlatformPageResponse
            {
                PlatformInfo = PlatformService.RenderPlatformInfo(x),
            }).ToList(),
            request,
            count);

        return Result(result);
    }

    public async Task<SysResult<bool>> SetAsync(SetRequest request)
    {
        Repository.Model.Platform? platform = null;
        if (request.PlatformId > 0)
        {
            platform = await DB.Platform.FindAsync(request.PlatformId);
            if (platform == null)
            {
                return Result(false, ErrorCode.SYS_RESOURCE_NOT_FOUND);
            }
        }
        else
        {
            platform = new Repository.Model.Platform
            {
                Id = Snowflake.NewID(),
                CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Flag = 0,
            };
            DB.Platform.Add(platform);
        }

        platform.Alias = request.Alias;
        platform.SiteLink = request.SiteLink;
        platform.UserName = request.UserName;
        platform.Password = CryptoHelper.AES_Encrypt(request.Password, Params.AES_KEY);
        platform.Keyword = request.Keyword;
        platform.UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await DB.SaveChangesAsync();
        PlatformService.CacheRemovePlatformList();
        return Result(true);
    }
}
