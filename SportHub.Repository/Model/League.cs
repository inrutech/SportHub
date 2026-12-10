using System;
using System.Collections.Generic;

namespace SportHub.Repository.Model;

public partial class League
{
    public long Id { get; set; }

    /// <summary>
    /// 1: League
    /// 2: Cup
    /// </summary>
    public long? LeagueCode { get; set; }

    public long Flag { get; set; }

    public long CreatedTime { get; set; }

    public long UpdatedTime { get; set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// 图片
    /// </summary>
    public string? Logo { get; set; }

    /// <summary>
    /// 名字
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 短名字
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 子联赛名字
    /// </summary>
    public string? SubLeagueName { get; set; }

    /// <summary>
    /// 总轮数
    /// </summary>
    public long? TotalRound { get; set; }

    /// <summary>
    /// 当前轮数
    /// </summary>
    public long? CurrentRound { get; set; }

    /// <summary>
    /// 国家编码
    /// </summary>
    public long? CountryCode { get; set; }

    /// <summary>
    /// 国家
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// 国家图片
    /// </summary>
    public string? CountryLogo { get; set; }

    /// <summary>
    /// 	0:International
    /// 1:Europe
    /// 2: America
    /// 3: Asia
    /// 4: Oceania
    /// 5: Africa
    /// </summary>
    public long? AreaCode { get; set; }
}
