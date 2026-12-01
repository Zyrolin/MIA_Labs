namespace MyWebApi.Interfaces;

public interface IDocumentRenderer
{
    void RenderHeader(string title, DateTime date);
    void RenderSection(string sectionTitle, Dictionary<string, string> fields);
    void RenderTable(string[] headers, List<string[]> rows);
    void RenderSummary(string notes, decimal totalCost, decimal deposit);
    string GetResult();
}