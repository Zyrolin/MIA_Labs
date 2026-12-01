using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class DocumentRendererFactory : IDocumentRendererFactory
{
    public IDocumentRenderer CreateRenderer(string? format)
    {
        return format?.Trim().ToLowerInvariant() switch
        {
            "json" => new JsonDocumentRenderer(),
            _ => new HtmlDocumentRenderer()
        };
    }
}
