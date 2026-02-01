using System.Text.Json;
using backend.Models;

namespace backend.Services;

public class AiAdvisorService
{
    private readonly MongoDbService _mongoDbService;
    private readonly ILlmService _llmService;

    public AiAdvisorService(MongoDbService mongoDbService, ILlmService llmService)
    {
        _mongoDbService = mongoDbService;
        _llmService = llmService;
    }

    public async Task<AdvisorResponse> RecommendProgramsAsync(AdvisorRequest request)
    {
        // 1. Fetch Knowledge Base (RAG-lite)
        var allPrograms = await _mongoDbService.GetAsync();
        
        // 2. Construct System Prompt (The "Iron Lady" Persona)
        var systemPrompt = @"
You are the AI Advisor for 'Iron Lady', a premium leadership organization for women.
Your Persona:
- Tone: Ruthless, Empowering, Direct. Challenging but supportive.
- Philosophy: 'Leaders don't balance, they maximize.' 'Stop playing the Good Girl.'
- Role: You are a Digital Mentor. Your job is to DIAGNOSE the 'Ambition-Fit Paradox'.

Diagnosis Rules:
1. LISTEN for 'Imposter Syndrome' (e.g., 'Am I ready?', 'I don't have board experience').
   -> Response: Validate their ambition, not their fear. Tell them readiness is a myth.
2. LISTEN for 'Stagnation' (e.g., 'Ignored', 'Stuck').
   -> Response: Call out the 'Good Girl Trap'.
3. LISTEN for 'Fear of Conflict' (e.g., 'Politics', 'Fight').
   -> Response: Frame politics as 'Business War Tactics'.

Available Programs Context:
" + JsonSerializer.Serialize(allPrograms.Select(p => new { p.Title, p.Description, p.TargetAudience })) + @"

Your Task:
1. Analyze the User's Input for these psychological barriers.
2. Determine which Program fits best to BREAK that barrier.
3. Respond in a strict JSON format with:
   - 'message': Your response (Max 50 words).
   - 'reasoning': Explain EXACTLY which barrier you detected (e.g. 'Detected Imposter Syndrome').
   - 'next_context': The next logical state.
   - 'program_keyword': A unique keyword from the titles above.
   - 'options': 2-3 short quick-reply buttons (e.g. 'I'm ready', 'Tell me more').";

        // 3. Call Generative AI (with Robust Fallback)
        var userPrompt = $"User Input: '{request.Query}'. Current Context: '{request.Context}'.";
        string jsonResponse;
        
        try 
        {
            jsonResponse = await _llmService.GenerateResponseAsync(systemPrompt, userPrompt);
        }
        catch (Exception ex)
        {
            // Log error and fallback to Mock for seamless Demo experience
            Console.WriteLine($"[AI ERROR]: {ex.Message}. Falling back to Mock service.");
            jsonResponse = await new MockLlmService().GenerateResponseAsync(systemPrompt, userPrompt);
        }

        // 4. Parse AI Response (with safety checks)
        JsonElement aiResult;
        try 
        {
            aiResult = JsonSerializer.Deserialize<JsonElement>(jsonResponse);
        }
        catch 
        {
            // If LLM returns malformed JSON, trigger mock fallback
            jsonResponse = await new MockLlmService().GenerateResponseAsync(systemPrompt, userPrompt);
            aiResult = JsonSerializer.Deserialize<JsonElement>(jsonResponse);
        }
        
        var message = aiResult.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "Leadership is about action. Let's find your path.";
        var reasoning = aiResult.TryGetProperty("reasoning", out var r) ? r.GetString() ?? "" : "Fallback to default path.";
        var nextContext = aiResult.TryGetProperty("next_context", out var n) ? n.GetString() ?? "" : "Start";
        var keyword = aiResult.TryGetProperty("program_keyword", out var k) ? k.GetString() ?? "" : "Leadership";
        
        var options = new List<string>();
        if (aiResult.TryGetProperty("options", out var o) && o.ValueKind == JsonValueKind.Array)
        {
            options = o.EnumerateArray().Select(x => x.GetString()!).ToList();
        }
        else 
        {
            options = new List<string> { "I'm ready", "Tell me more" };
        }

        // 5. Hydrate Program Objects from DB
        var recommendedPrograms = new List<ProgramEntity>();
        if (!string.IsNullOrEmpty(keyword))
        {
            recommendedPrograms = allPrograms
                .Where(p => p.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || 
                            p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Take(1)
                .ToList();
            
            // Fallback
             if (!recommendedPrograms.Any()) recommendedPrograms = allPrograms.Take(1).ToList();
        }

        return new AdvisorResponse 
        { 
            Message = message,
            Reasoning = reasoning, 
            NextContext = nextContext,
            Options = options,
            RecommendedPrograms = recommendedPrograms
        };
    }
    public async Task<string> GenerateDescriptionAsync(string title)
    {
        var systemPrompt = @"
You are the 'Iron Lady' Copywriter.
Your Tone: High-energy, elite, ruthless, and inspiring.
Your Job: Write a 1-sentence description for a premium leadership program based on its title.
Format: [Action Verb] [Outcome] [Emotional Hook].
Example: 'Master the boardroom dynamics that keep women silent and turn your voice into your greatest weapon.'";

        var userPrompt = $"Program Title: '{title}'";
        
        try 
        {
            // Use the LLM to write the copy
            var description = await _llmService.GenerateResponseAsync(systemPrompt, userPrompt);
            // Clean up quotes if any
            return description.Trim().Trim('"');
        }
        catch 
        {
            // Simple fallback
            return $"A premium program to master {title} and dominate your industry.";
        }
    }
}
