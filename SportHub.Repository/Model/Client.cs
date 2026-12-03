using System;
using System.Collections.Generic;

namespace SportHub.Repository.Model;

public partial class Client
{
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
    /// cpu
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

    public long Flag { get; set; }

    public long CreatedTime { get; set; }

    public long UpdatedTime { get; set; }
}
