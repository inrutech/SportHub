using System.Text.Json.Serialization;

namespace SportHub.Domain.Client.ISport.Response;

public class LeagueResponse
{
    [JsonPropertyName("leagueId")]
    public long LeagueId { get; set; }

    [JsonPropertyName("type")]
    public long Type { get; set; }

    [JsonPropertyName("color")]
    public string Color { get; set; }

    [JsonPropertyName("logo")]
    public string Logo { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("shortName")]
    public string ShortName { get; set; }

    [JsonPropertyName("subLeagueName")]
    public string SubLeagueName { get; set; }

    [JsonPropertyName("totalRound")]
    public long TotalRound { get; set; }

    [JsonPropertyName("currentRound")]
    public long CurrentRound { get; set; }

    [JsonPropertyName("currentSeason")]
    public string CurrentSeason { get; set; }

    [JsonPropertyName("countryId")]
    public long CountryId { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; }

    [JsonPropertyName("countryLogo")]
    public string CountryLogo { get; set; }

    [JsonPropertyName("areaId")]
    public long AreaId { get; set; }
}