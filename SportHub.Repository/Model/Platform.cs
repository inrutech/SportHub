using System;
using System.Collections.Generic;

namespace SportHub.Repository.Model;

public partial class Platform
{
    public long Id { get; set; }

    /// <summary>
    /// 别名
    /// </summary>
    public string? Alias { get; set; }

    /// <summary>
    /// 网站链接
    /// </summary>
    public string? SiteLink { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// 关键词
    /// </summary>
    public string? Keyword { get; set; }

    public long Flag { get; set; }

    public long CreatedTime { get; set; }

    public long UpdatedTime { get; set; }

    /// <summary>
    /// 平台类型
    /// </summary>
    public long? PlatformCode { get; set; }
}
