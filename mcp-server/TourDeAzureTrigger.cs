using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class TourDeAzureTrigger
{
    private readonly ILogger<TourDeAzureTrigger> _logger;

    public TourDeAzureTrigger(ILogger<TourDeAzureTrigger> logger)
    {
        _logger = logger;
    }

    [Function(nameof(GetTourDeAzureTitle))]
    public string GetTourDeAzureTitle(
        [McpToolTrigger("get_tour_de_azure_title", "Gets title about the Tour de Azure.")]
            ToolInvocationContext context,
    [McpToolProperty("edition", "The edition number.", isRequired: true)] int edition)
    {

        return edition switch
        {
            1 => "AI Document Intelligenceに入門しよう！",
            2 => "Azure AI Searchのインデクシングに入門しよう！",
            3 => "Azure上にRAGシステムを構築しよう！",
            4 => "RAGの性能を評価しよう！",
            5 => "安全なAIアプリケーションを構築しよう",
            _ => "To Be Continued..."
        };
    }
}