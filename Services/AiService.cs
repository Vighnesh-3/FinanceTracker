using System.ClientModel;
using financeTracker.Api.Data;
using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Chat;

namespace financeTracker.Api.Services;

public class AiService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _appDbContext;

    public AiService(IConfiguration configuration, AppDbContext appDbContext)
    {
        _configuration = configuration;
        _appDbContext = appDbContext;
    }

    public async Task<string> CategorizeTransactionAsync(string description)
    {
        var categories = await _appDbContext.Categories
            .Select(c => c.Name)
            .ToListAsync();

        var categoryList = string.Join(", ", categories);

        var prompt = $@"You are a financial assistant.
Based on the transaction description provided, return only the category name from this list: {categoryList}.
Do not return anything else. No explanation, no punctuation, just the category name.

Example:
Transaction description: Swiggy Order
Category: Food

Now categorize this:
Transaction description: {description}
Category:";

        var client = new OpenAIClient(
            new ApiKeyCredential(_configuration["Groq:ApiKey"]!),
            new OpenAIClientOptions
            {
                Endpoint = new Uri("https://api.groq.com/openai/v1")
            });

        var chatClient = client.GetChatClient(_configuration["Groq:Model"]);
        
        var response = await chatClient.CompleteChatAsync(
            new UserChatMessage(prompt)
        );

        return response.Value.Content[0].Text.Trim();
    }
}