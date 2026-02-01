using backend.Models;

namespace backend.Services;

public interface ILlmService
{
    Task<string> GenerateResponseAsync(string systemPrompt, string userPrompt);
}

// Mock implementation for Demo purposes (simulating OpenAI)
public class MockLlmService : ILlmService
{
    public MockLlmService()
    {
    }

    public async Task<string> GenerateResponseAsync(string systemPrompt, string userPrompt)
    {
        // In a real scenario, this would call OpenAI API with the prompts.
        // For this demo, we parse the "Prompts" locally to simulate the AI decision making.
        
        // 1. Simulate "Thinking" / Latency
        await Task.Delay(800);

        // 2. Simple Heuristic "Brain" (simulating what the LLM would output based on the prompt instructions)
        var lowerQuery = userPrompt.ToLower();
        
        // Default Response Structure
        string message = "Leadership is a journey, not a destination. You are capable of more than you admit. Shall we find your true baseline?";
        string context = "Silver_Path";
        string reasoning = "Detected generic ambition. Funneling to Leadership Essentials.";
        var options = new List<string> { "I'm ready to scale", "Tell me about Mission 10 Million" };
        var programKeyword = "Leadership";

        if (lowerQuery.Contains("board") || lowerQuery.Contains("director"))
        {
            message = "The boardroom is a battlefield of influence, not just competence. You don't ask for a seat; you take it. Are you ready to build the governance muscles required?";
            context = "Platinum_Path";
            reasoning = "Targeted intent for 'Board/C-Suite'. Matched with '100 Board Members Program'.";
            options = new List<string> { "Take the seat", "Show me the strategy" };
            programKeyword = "Board";
        }
        else if (lowerQuery.Contains("politics") || lowerQuery.Contains("dynamism") || lowerQuery.Contains("bias"))
        {
             message = "Politics is simply'Human Engineering'. If you ignore it, you become its victim. We teach you 'Business War Tactics' to win without losing your integrity.";
             context = "Gold_Path";
             reasoning = "Detected 'Systemic Inertia' pain point. Matched with 'Master of Business Warfare'.";
             options = new List<string> { "Master the tactics", "Is this ethical?" };
             programKeyword = "Warfare";
        }
        else if (lowerQuery.Contains("entrepreneur") || lowerQuery.Contains("startup") || lowerQuery.Contains("scale"))
        {
             message = "Moving from 'Founder' to 'Leader' is the hardest transition. Most women play small to stay safe. 'Mission 10 Million' starts with your first 10X jump. Ready?";
             context = "Entrepreneur_Path";
             reasoning = "Detected 'Growth Mindset'. Matched with 'Entrepreneurship Leadership'.";
             options = new List<string> { "10X my business", "What is Mission 10 Million?" };
             programKeyword = "Gold";
        }
        else if (lowerQuery.Contains("ai") || lowerQuery.Contains("engineer") || lowerQuery.Contains("tech") || lowerQuery.Contains("developer"))
        {
             message = "Technical brilliance alone won't get you to the C-Suite. You need to translate code into revenue and strategy. Let's turn you from a 'doer' into a 'visionary'.";
             context = "Tech_Leader_Path";
             reasoning = "Detected 'Technical Specialist' pivot. Matched with 'Ai engineer' or 'Tech Leadership'.";
             options = new List<string> { "Pivot to Strategy", "Lead Technical Teams" };
             programKeyword = "Ai"; // Matches the "Ai engineer" program title
        }

        // 3. Return a "JSON" string that our service will parse (mimicking OpenAI JSON mode)
        return $@"
        {{
            ""message"": ""{message}"",
            ""reasoning"": ""{reasoning}"",
            ""next_context"": ""{context}"",
            ""program_keyword"": ""{programKeyword}"",
            ""options"": [""{string.Join("\",\"", options)}""]
        }}";
    }
}
