using System.ComponentModel.DataAnnotations;

namespace TextMatch.Models;

public class TextComparisonRequest
{
    public const int MaxTextLength = 10_000;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Text1 is required and cannot be empty.")]
    [MaxLength(MaxTextLength, ErrorMessage = "Text1 cannot exceed 10000 characters.")]
    public string Text1 { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Text2 is required and cannot be empty.")]
    [MaxLength(MaxTextLength, ErrorMessage = "Text2 cannot exceed 10000 characters.")]
    public string Text2 { get; set; } = string.Empty;
}
