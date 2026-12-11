using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using OtpNet;

using SportHub.Core;
using SportHub.Core.Code;
using SportHub.Domain.Client.IM;
using SportHub.Domain.Client.IM.Response;
using SportHub.Domain.Other.Request;
using SportHub.Repository.Model;

using Zero.Core.Extensions;
using Zero.Core.Result;
using Zero.Core.Util;

namespace SportHub.Service.Other;

public class InitService(IServiceProvider provider) : BaseService(provider)
{
    public async Task<SysResult<bool>> InitConfigAsync(bool isReset = false)
    {
        //if (HostEnvironment.IsProduction())
        //{
        //    return Result(false);
        //}
        if (!isReset)
        {
            var exists = await DB.Config.AnyAsync();
            if (exists)
            {
                return Result(false, ErrorCode.USER_CUSTOM, "已初始化");
            }
        }
        else
        {
            await DB.Config.ExecuteDeleteAsync();
            await DB.SaveChangesAsync();
        }

        Dictionary<ConfigCode, List<(long hash, DataCode dateCode, string value)>> array = new()
        {
            [ConfigCode.Base] =
            [
                (GlobalHash.LoginToken, DataCode.String, "24e26089-0397-436a-a8c3-593f9d46be2a"),
                (GlobalHash.IMApiKey, DataCode.String, "qfikVgt8xiRiLFD4hOkx"),
                (GlobalHash.CloudSecretKey, DataCode.String, "627AED6A-17A0-4C98-8A9F-6F4EDA1CFD3D")
            ]
        };

        var configList = new List<Config>();
        foreach (var (configCode, list) in array)
        {
            var index = 1;
            foreach (var (hash, dataCode, value) in list)
            {
                var config = new Config
                {
                    Id = Snowflake.NewID(),
                    ConfigCode = (long)configCode,
                    DataCode = (long)dataCode,
                    GlobalHash = hash,
                    Value = value,
                    Sort = index++,
                    Flag = 0,
                    CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };

                configList.Add(config);
            }
        }

        await DB.Config.AddRangeAsync(configList);
        await DB.SaveChangesAsync();

        return Result(true);
    }

    public async Task<SysResult<bool>> InitAdminAsync()
    {
        var exists = await DB.Admin.AnyAsync();
        if (exists)
        {
            return Result(false, ErrorCode.USER_CUSTOM, "已初始化");
        }
        var secretKey = KeyGeneration.GenerateRandomKey(20);
        var base32Secret = Base32Encoding.ToString(secretKey);
        var admin = new Repository.Model.Admin
        {
            Id = Snowflake.NewID(),
            Alias = "默认管理员",
            CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Flag = 0,
            LoginName = "admin",
            Password = CryptoHelper.AES_Encrypt(CryptoHelper.MD5_Encrypt("000000"), Params.AES_KEY),
            GoogleAuthSecret = base32Secret,
            UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        };
        await DB.Admin.AddAsync(admin);
        await DB.SaveChangesAsync();

        return Result(true);
    }

    public async Task<SysResult<bool>> InitLeagueAsync()
    {
        var r = await ISportClient.LeageGetAsync();
        if (r.OccurError)
        {
            return Result(false, ErrorCode.USER_CUSTOM, "获取联赛列表失败");
        }
        await DB.League.ExecuteDeleteAsync();
        var list = r.Result.Data.Select(x => new League
        {
            Id = x.LeagueId,
            Name = x.Name,
            ShortName = x.ShortName,
            AreaCode = x.AreaId,
            Color = x.Color,
            Country = x.Country,
            CountryCode = x.CountryId,
            CountryLogo = x.CountryLogo,
            CurrentRound = x.CurrentRound,
            LeagueCode = x.Type,
            Logo = x.Logo,
            SubLeagueName = x.SubLeagueName,
            TotalRound = x.TotalRound,
            Flag = 0,
            CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        }).ToList();
        // 这里可以根据需要将联赛列表保存到数据库中
        await DB.League.AddRangeAsync(list);
        await DB.SaveChangesAsync();

        return Result(true);
    }

    public async Task<SysResult<bool>> InitTeamAsync()
    {
        var r = await ISportClient.TeamGetAsync();
        if (r.OccurError)
        {
            return Result(false, ErrorCode.USER_CUSTOM, "获取球队列表失败");
        }

        await DB.Team.ExecuteDeleteAsync();
        var list = r.Result.Data.Select(x => new Team
        {
            Id = x.TeamId,
            Name = x.Name,
            Address = x.Address,
            Area = x.Area,
            Capacity = x.Capacity,
            Coach = x.Coach,
            CountryLogo = x.Logo,
            FoundingDate = x.FoundingDate,
            Logo = x.Logo,
            LeagueId = x.LeagueId,
            Venue = x.Venue,
            Website = x.Website,
            Flag = 0,
            CreatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            UpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        }).ToList();
        // 这里可以根据需要将联赛列表保存到数据库中
        await DB.Team.AddRangeAsync(list);
        await DB.SaveChangesAsync();

        return Result(true);
    }
}