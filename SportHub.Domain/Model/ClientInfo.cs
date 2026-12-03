namespace SportHub.Domain.Model;

/// <summary>
/// 客户端
/// </summary>
public partial class ClientInfo
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 机器名
    /// </summary>
    public string? HostName { get; set; }

    /// <summary>
    /// 当前任务编号
    /// </summary>
    public long? CurrentTaskId { get; set; }

    /// <summary>
    /// CPU
    /// </summary>
    public decimal? Cpu { get; set; }

    /// <summary>
    /// 内存
    /// </summary>
    public decimal? Memory { get; set; }

    /// <summary>
    /// 版本号
    /// </summary>
    public string? Version { get; set; }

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
