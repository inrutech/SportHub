using System.ComponentModel.DataAnnotations;

namespace SportHub.Domain.Admin.Request.Platform;

public class SetRequest
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public long? PlatformId { get; set; }

    /// <summary>
    /// 别名
    /// </summary>
    [Required]
    public string? Alias { get; set; }

    /// <summary>
    /// 网站链接
    /// </summary>
    [Required]
    public string? SiteLink { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    [Required]
    public string? UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [Required]
    public string? Password { get; set; }

    /// <summary>
    /// 关键词
    /// </summary>
    public string? Keyword { get; set; }
}
