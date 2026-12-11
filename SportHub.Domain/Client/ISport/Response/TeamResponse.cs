using System.Text.Json.Serialization;

namespace SportHub.Domain.Client.ISport.Response;

public class TeamResponse
{
    [JsonPropertyName("teamId")]
    public long TeamId { get; set; }

    [JsonPropertyName("leagueId")]
    public long LeagueId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("logo")]
    public string Logo { get; set; }

    [JsonPropertyName("foundingDate")]
    public string FoundingDate { get; set; }

    [JsonPropertyName("address")]
    public string Address { get; set; }

    [JsonPropertyName("area")]
    public string Area { get; set; }

    [JsonPropertyName("venue")]
    public string Venue { get; set; }

    [JsonPropertyName("capacity")]
    public long Capacity { get; set; }

    [JsonPropertyName("coach")]
    public string Coach { get; set; }

    [JsonPropertyName("website")]
    public string Website { get; set; }

    [JsonPropertyName("isNational")]
    public bool? IsNational { get; set; }

    [JsonPropertyName("country_logo")]
    public string? CountryLogo { get; set; }
}