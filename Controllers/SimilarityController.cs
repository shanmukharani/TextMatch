using Microsoft.AspNetCore.Mvc;
using TextMatch.DTOs;
using TextMatch.Models;
using TextMatch.Services;

namespace TextMatch.Controllers;

[ApiController]
[Route("api/similarity")]
public class SimilarityController : ControllerBase
{
    private readonly ISimilarityService _service;

    public SimilarityController(ISimilarityService service)
    {
        _service = service;
    }

    /// <summary>Compares two texts using Jaccard similarity.</summary>
    [HttpPost("compare")]
    [ProducesResponseType(typeof(SimilarityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<SimilarityResponse> Compare([FromBody] TextComparisonRequest request)
    {
        // [ApiController] already rejected null/empty/too-long input via data annotations.
        try
        {
            return Ok(_service.Compare(request.Text1, request.Text2));
        }
        catch (ArgumentException ex)
        {
            // Text made only of punctuation/symbols has no words to compare.
            var field = ex.ParamName == "text2" ? nameof(request.Text2) : nameof(request.Text1);
            var message = ex.Message.Split(" (Parameter")[0];
            ModelState.AddModelError(field, message);
            return ValidationProblem(ModelState);
        }
    }
}
