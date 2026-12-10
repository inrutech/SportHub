using System.Text.Json.Serialization;

namespace SportHub.Domain.Client.ISport.Response;

public class ResultInfo<T>
{
    [JsonPropertyName("code")]
    public long Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("data")]
    public List<T> Data { get; set; }
}