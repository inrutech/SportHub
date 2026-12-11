using System;
using System.Collections.Generic;

namespace SportHub.Repository.Model;

public partial class Team
{
    public long Id { get; set; }

    public long? LeagueId { get; set; }

    public long Flag { get; set; }

    public long CreatedTime { get; set; }

    public long UpdatedTime { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string? Name { get; set; }

    public string? Logo { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 区域
    /// </summary>
    public string? Area { get; set; }

    /// <summary>
    /// 主场名称
    /// </summary>
    public string? Venue { get; set; }

    /// <summary>
    /// 容量
    /// </summary>
    public long? Capacity { get; set; }

    /// <summary>
    /// 教练
    /// </summary>
    public string? Coach { get; set; }

    /// <summary>
    /// 网站
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// 国家图片,只有国家队才有
    /// </summary>
    public string? CountryLogo { get; set; }

    /// <summary>
    /// 成立日期
    /// </summary>
    public string? FoundingDate { get; set; }
}
