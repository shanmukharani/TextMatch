using System.Text.Json.Serialization;

namespace TextMatch.DTOs;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SimilarityLevel
{
    Low,
    Moderate,
    High
}

public class SimilarityResponse
{
    public string Text1 { get; set; } = string.Empty;
    public string Text2 { get; set; } = string.Empty;

    /// <summary>Jaccard similarity as a percentage (0-100), rounded to 2 decimals.</summary>
    public double SimilarityPercentage { get; set; }

    public SimilarityLevel Classification { get; set; }
    public string Algorithm { get; set; } = "Jaccard";

    public List<string> Text1Words { get; set; } = new();
    public List<string> Text2Words { get; set; } = new();
    public List<string> CommonWords { get; set; } = new();

    public int CommonWordCount { get; set; }
    public int TotalUniqueWordCount { get; set; }
}
