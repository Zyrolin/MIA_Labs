using System.Text;
using System.Web;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class HtmlDocumentRenderer : IDocumentRenderer
{
    private readonly StringBuilder _htmlBuilder = new();

    public HtmlDocumentRenderer()
    {
        _htmlBuilder.AppendLine("<!DOCTYPE html>");
        _htmlBuilder.AppendLine("<html lang=\"uk\">");
        _htmlBuilder.AppendLine("<head>");
        _htmlBuilder.AppendLine("    <meta charset=\"UTF-8\">");
        _htmlBuilder.AppendLine("    <style>");
        _htmlBuilder.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; color: #333; }");
        _htmlBuilder.AppendLine("        h1 { color: #1a5276; border-bottom: 2px solid #1a5276; padding-bottom: 10px; }");
        _htmlBuilder.AppendLine("        .date { color: #7f8c8d; font-size: 0.9em; margin-bottom: 20px; }");
        _htmlBuilder.AppendLine("        .section { margin-bottom: 20px; background: #f8f9fa; padding: 15px; border-radius: 4px; }");
        _htmlBuilder.AppendLine("        .section h2 { margin-top: 0; color: #2c3e50; font-size: 1.2em; }");
        _htmlBuilder.AppendLine("        .section-item { margin: 5px 0; }");
        _htmlBuilder.AppendLine("        table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }");
        _htmlBuilder.AppendLine("        th, td { border: 1px solid #bdc3c7; padding: 8px 12px; text-align: left; }");
        _htmlBuilder.AppendLine("        th { background-color: #34495e; color: white; }");
        _htmlBuilder.AppendLine("        .summary { background: #eaf2f8; padding: 15px; border-left: 5px solid #2980b9; margin-top: 20px; }");
        _htmlBuilder.AppendLine("    </style>");
        _htmlBuilder.AppendLine("</head>");
        _htmlBuilder.AppendLine("<body>");
    }

    public void RenderHeader(string title, DateTime date)
    {
        _htmlBuilder.AppendLine($"    <h1>{HttpUtility.HtmlEncode(title)}</h1>");
        _htmlBuilder.AppendLine($"    <div class=\"date\">Дата формування: {date:yyyy-MM-dd HH:mm:ss} UTC</div>");
    }

    public void RenderSection(string sectionTitle, Dictionary<string, string> fields)
    {
        _htmlBuilder.AppendLine("    <div class=\"section\">");
        _htmlBuilder.AppendLine($"        <h2>{HttpUtility.HtmlEncode(sectionTitle)}</h2>");
        foreach (var field in fields)
        {
            _htmlBuilder.AppendLine($"        <div class=\"section-item\"><strong>{HttpUtility.HtmlEncode(field.Key)}:</strong> {HttpUtility.HtmlEncode(field.Value)}</div>");
        }
        _htmlBuilder.AppendLine("    </div>");
    }

    public void RenderTable(string[] headers, List<string[]> rows)
    {
        _htmlBuilder.AppendLine("    <table>");
        _htmlBuilder.AppendLine("        <thead>");
        _htmlBuilder.AppendLine("            <tr>");
        foreach (var header in headers)
        {
            _htmlBuilder.AppendLine($"                <th>{HttpUtility.HtmlEncode(header)}</th>");
        }
        _htmlBuilder.AppendLine("            </tr>");
        _htmlBuilder.AppendLine("        </thead>");
        _htmlBuilder.AppendLine("        <tbody>");
        foreach (var row in rows)
        {
            _htmlBuilder.AppendLine("            <tr>");
            foreach (var cell in row)
            {
                _htmlBuilder.AppendLine($"                <td>{HttpUtility.HtmlEncode(cell)}</td>");
            }
            _htmlBuilder.AppendLine("            </tr>");
        }
        _htmlBuilder.AppendLine("        </tbody>");
        _htmlBuilder.AppendLine("    </table>");
    }

    public void RenderSummary(string notes, decimal totalCost, decimal deposit)
    {
        _htmlBuilder.AppendLine("    <div class=\"summary\">");
        if (!string.IsNullOrWhiteSpace(notes))
        {
            _htmlBuilder.AppendLine($"        <p><strong>Примітки:</strong> {HttpUtility.HtmlEncode(notes)}</p>");
        }
        _htmlBuilder.AppendLine($"        <p><strong>Загальна вартість оренди:</strong> {totalCost:F2} грн</p>");
        _htmlBuilder.AppendLine($"        <p><strong>Сума застави:</strong> {deposit:F2} грн</p>");
        _htmlBuilder.AppendLine("    </div>");
    }

    public string GetResult()
    {
        var result = new StringBuilder(_htmlBuilder.ToString());
        result.AppendLine("</body>");
        result.AppendLine("</html>");
        return result.ToString();
    }
}