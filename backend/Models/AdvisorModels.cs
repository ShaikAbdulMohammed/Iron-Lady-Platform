using backend.Models;

namespace backend.Models;

public class AdvisorRequest
{
    public string Query { get; set; } = string.Empty;
    public string Context { get; set; } = "Start"; // State tracking: Start, Agitation, Diagnosis, Recommendation
}

public class AdvisorResponse
{
    public string Message { get; set; } = string.Empty;
    public string Reasoning { get; set; } = string.Empty; // Explanation of AI decision
    public string NextContext { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public List<ProgramEntity> RecommendedPrograms { get; set; } = new();
}
