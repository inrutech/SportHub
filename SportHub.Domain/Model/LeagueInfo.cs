using SportHub.Core.Code;

namespace SportHub.Domain.Model;

/// <summary>
/// 联赛
/// </summary>
public partial class LeagueInfo
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 联赛类型
    /// </summary>
    public LeagueCode? LeagueCode { get; set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// 徽标
    /// </summary>
    public string? Logo { get; set; }

    /// <summary>
    /// 联赛名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 联赛简称
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 子联赛名称
    /// </summary>
    public string? SubLeagueName { get; set; }

    /// <summary>
    /// 总轮数
    /// </summary>
    public long? TotalRound { get; set; }

    /// <summary>
    /// 当前轮次
    /// </summary>
    public long? CurrentRound { get; set; }

    /// <summary>
    /// 国家代码
    /// </summary>
    public long? CountryCode { get; set; }

    /// <summary>
    /// 国家
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// 国家徽标
    /// </summary>
    public string? CountryLogo { get; set; }

    /// <summary>
    /// 区域代码
    /// </summary>
    public long? AreaCode { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public long CreatedTime { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public long UpdatedTime { get; set; }

    /// <summary>
    /// 是否禁用
    /// </summary>
    public bool Disabled { get; set; }
}
