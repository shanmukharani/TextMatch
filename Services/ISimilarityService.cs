using TextMatch.DTOs;

namespace TextMatch.Services;

public interface ISimilarityService
{
    /// <exception cref="ArgumentException">Thrown when either text has no usable words.</exception>
    SimilarityResponse Compare(string text1, string text2);
}
