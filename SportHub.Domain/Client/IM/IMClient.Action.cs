using Microsoft.Extensions.Logging;

using SportHub.Domain.Client.IM.Response;

using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

using Zero.Core.Result;

namespace SportHub.Domain.Client.IM;

public partial class IMClient
{
    public Task<SysResult<GetOrderQueryResponse>> GetOrderQueryAsync(
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        string? orderId = null,
        int settled = 0)
    {
        var eastTimorTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dili");
        var eastTimorStartTime = TimeZoneInfo.ConvertTime(startTime, eastTimorTimeZone);
        var eastTimorEndTime = TimeZoneInfo.ConvertTime(endTime, eastTimorTimeZone);

        var payload = new Dictionary<string, object?>()
        {
            ["start_time"] = eastTimorStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
            ["end_time"] = eastTimorEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
            ["settled"] = settled,
            ["orderid"] = orderId
        };

        var headers = new Dictionary<string, string>
        {
            ["X-Api-Key"] = IMConfig.SecretKey,
        };

        return PostAsync<GetOrderQueryResponse>("/overt/getOrders", null, payload, headers);
    }

}
