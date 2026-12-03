using System.ComponentModel.DataAnnotations;

namespace SportHub.Domain.Other.Request;

public class PingRequest
{
    /// <summary>
    /// 编号
    /// </summary>
    [Required]
    public long? ClientId { get; set; }
     
    [Required]
    public string? HostName { get; set; }
    
    /// <summary>
    /// 页面数
    /// </summary>
    [Required]
    public long? CurrentTaskId { get; set; }

    /// <summary>
    /// CPU消耗
    /// </summary>
    [Required]
    public decimal? Cpu { get; set; }

    /// <summary>
    /// 内存消耗
    /// </summary>
    [Required]
    public decimal? Memory { get; set; }

    /// <summary>
    /// 版本号
    /// </summary>
    [Required]
    public Version? Version { get; set; }
    
}