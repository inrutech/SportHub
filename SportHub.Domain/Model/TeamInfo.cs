namespace SportHub.Domain.Model;

/// <summary>
/// 球队
/// </summary>
public partial class TeamInfo
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 联赛编号
    /// </summary>
    public long? LeagueId { get; set; }

    /// <summary>
    /// 球队名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 球队徽标
    /// </summary>
    public string? Logo { get; set; }

    /// <summary>
    /// 成立时间
    /// </summary>
    public string? FoundingDate { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 区域
    /// </summary>
    public string? Area { get; set; }

    /// <summary>
    /// 场馆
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
    /// 国家徽标
    /// </summary>
    public string? CountryLogo { get; set; }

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
