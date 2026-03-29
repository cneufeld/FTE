using System.Text.Json.Serialization;

namespace FTE.Web.Models;

public class TreeData
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("neighbourhood_name")]
    public string? NeighbourhoodName { get; set; }

    [JsonPropertyName("location_type")]
    public string? LocationType { get; set; }

    [JsonPropertyName("species_botanical")]
    public string? SpeciesBotanical { get; set; }

    [JsonPropertyName("species")]
    public string? Species { get; set; }

    [JsonPropertyName("genus")]
    public string? Genus { get; set; }

    [JsonPropertyName("diameter_breast_height")]
    public string? DiameterBreastHeight { get; set; }

    [JsonPropertyName("condition_percent")]
    public string? ConditionPercent { get; set; }

    [JsonPropertyName("planted_date")]
    public DateTime? PlantedDate { get; set; }

    [JsonPropertyName("owner")]
    public string? Owner { get; set; }

    [JsonPropertyName("bears_edible_fruit")]
    public bool BearsEdibleFruit { get; set; }

    [JsonPropertyName("count")]
    public string? Count { get; set; }

    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }

    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    [JsonPropertyName("geometry_point")]
    public GeometryPoint? GeometryPoint { get; set; }
}

public class Location
{
    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }

    [JsonPropertyName("human_address")]
    public string? HumanAddress { get; set; }
}

public class GeometryPoint
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("coordinates")]
    public double[]? Coordinates { get; set; }
}
