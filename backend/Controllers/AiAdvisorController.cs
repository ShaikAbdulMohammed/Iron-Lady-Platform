using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("api/ai")]
public class AiAdvisorController : ControllerBase
{
    private readonly AiAdvisorService _advisorService;

    public AiAdvisorController(AiAdvisorService advisorService)
    {
        _advisorService = advisorService;
    }

    [HttpPost("program-advisor")]
    public async Task<IActionResult> GetRecommendation([FromBody] AdvisorInputModel input)
    {
        if (input == null) return BadRequest("Input is required.");

        // Map specific inputs to the generic query/context if needed, 
        // or we can extend the service. 
        // For now, we will format them into a rich query string for the existing service
        // to leverage the Prompt Logic we already built.
        
        var richQuery = $"Goal: {input.Goal}. Experience: {input.Experience}. Interest: {input.Interest}.";
        
        var request = new AdvisorRequest 
        { 
            Query = richQuery, 
            Context = "Start" // Start fresh
        };

        var response = await _advisorService.RecommendProgramsAsync(request);

        return Ok(response);
    }

    [HttpPost("generate-description")]
    public async Task<IActionResult> GenerateDescription([FromBody] DescriptionRequest request)
    {
        if (string.IsNullOrEmpty(request.Title)) return BadRequest("Title is required.");
        
        var description = await _advisorService.GenerateDescriptionAsync(request.Title);
        return Ok(new { description });
    }
}

public class DescriptionRequest
{
    public string Title { get; set; } = "";
}
