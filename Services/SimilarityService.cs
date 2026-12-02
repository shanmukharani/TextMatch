using Microsoft.Extensions.Options;
using TextMatch.DTOs;
using TextMatch.Utilities;

namespace TextMatch.Services;

public class SimilaritySettings
{
    public double LowThreshold { get; set; } = 30;   // below this   => Low
    public double HighThreshold { get; set; } = 70;  // this or more => High
}

public class SimilarityService : ISimilarityService
{
    private readonly SimilaritySettings _settings;

    public SimilarityService(IOptions<SimilaritySettings> options)
    {
        _settings = options.Value;
    }

    public SimilarityResponse Compare(string text1, string text2)
    {
        var setA = TextPreprocessor.Tokenize(text1).ToHashSet();
        var setB = TextPreprocessor.Tokenize(text2).ToHashSet();

        if (setA.Count == 0)
            throw new ArgumentException("Text1 must contain at least one letter or digit.", nameof(text1));
        if (setB.Count == 0)
            throw new ArgumentException("Text2 must contain at least one letter or digit.", nameof(text2));

        var intersection = setA.Intersect(setB).ToList();
        var unionCount = setA.Union(setB).Count();

        // J(A,B) = |A ∩ B| / |A ∪ B| * 100   (unionCount is never 0 here)
        var percentage = Math.Round((double)intersection.Count / unionCount * 100, 2);

        return new SimilarityResponse
        {
            Text1 = text1,
            Text2 = text2,
            SimilarityPercentage = percentage,
            Classification = Classify(percentage),
            Text1Words = setA.OrderBy(w => w, StringComparer.Ordinal).ToList(),
            Text2Words = setB.OrderBy(w => w, StringComparer.Ordinal).ToList(),
            CommonWords = intersection.OrderBy(w => w, StringComparer.Ordinal).ToList(),
            CommonWordCount = intersection.Count,
            TotalUniqueWordCount = unionCount
        };
    }

    private SimilarityLevel Classify(double percentage) =>
        percentage >= _settings.HighThreshold ? SimilarityLevel.High
        : percentage >= _settings.LowThreshold ? SimilarityLevel.Moderate
        : SimilarityLevel.Low;
}
