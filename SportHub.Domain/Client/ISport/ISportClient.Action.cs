
using SportHub.Domain.Client.ISport.Response;
using SportHub.Domain.Cloud.Request.Client;
using SportHub.Domain.Cloud.Request.Task;
using SportHub.Domain.Cloud.Response.Task;

using Zero.Core.Extensions;
using Zero.Core.Result;

namespace SportHub.Domain.Client.ISport;

public partial class ISportClient
{
    /// <summary>
    /// get league
    /// </summary>
    /// <returns></returns>
    public Task<SysResult<ResultInfo<LeagueResponse>>> LeageGetAsync()
    {
        return GetAsync<ResultInfo<LeagueResponse>>("/sport/football/league");
    }

    /// <summary>
    /// get team
    /// </summary>
    /// <returns></returns>
    public Task<SysResult<ResultInfo<TeamResponse>>> TeamGetAsync()
    {
        // var data = await File.ReadAllTextAsync(@"d:\1.txt");
        // return new SysResult<ResultInfo<TeamResponse>>
        // {
        //     Code = ErrorCode.SYS_SUCCESS,
        //     Result = data.DeserializeJson<ResultInfo<TeamResponse>>()
        // };
        return GetAsync<ResultInfo<TeamResponse>>("/sport/football/team");
    }
}