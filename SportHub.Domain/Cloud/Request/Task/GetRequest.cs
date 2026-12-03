using System.ComponentModel.DataAnnotations;

namespace SportHub.Domain.Cloud.Request.Task;

public class GetRequest
{
    /// <summary>
    /// 编号
    /// </summary>
    [Required]
    public long? ClientId { get; set; }

}