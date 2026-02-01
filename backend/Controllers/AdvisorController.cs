using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdvisorController : ControllerBase
{
    private readonly AiAdvisorService _aiService;

    public AdvisorController(AiAdvisorService aiService) =>
        _aiService = aiService;

    [HttpPost("recommend")]
    public async Task<ActionResult<AdvisorResponse>> Recommend([FromBody] AdvisorRequest request)
    {
        // Allow empty query if Context is 'Start'
        if (string.IsNullOrWhiteSpace(request.Query) && request.Context != "Start")
        {
             // return BadRequest("Please provide a query."); 
             // Be more lenient for demo flow
        }

        var response = await _aiService.RecommendProgramsAsync(request);
        return Ok(response);
    }
}
