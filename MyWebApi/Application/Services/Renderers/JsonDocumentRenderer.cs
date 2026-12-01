using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class JsonDocumentRenderer : IDocumentRenderer
{
    private string _title = string.Empty;
    private DateTime _date;
    private readonly Dictionary<string, Dictionary<string, string>> _sections = new();
    private readonly List<string> _tableHeaders = new();
    private readonly List<Dictionary<string, string>> _tableRows = new();
    private string _notes = string.Empty;
    private decimal _totalCost;
    private decimal _deposit;

    public void RenderHeader(string title, DateTime date)
    {
        _title = title;
        _date = date;
    }

    public void RenderSection(string sectionTitle, Dictionary<string, string> fields)
    {
        _sections[sectionTitle] = new Dictionary<string, string>(fields);
    }

    public void RenderTable(string[] headers, List<string[]> rows)
    {
        _tableHeaders.Clear();
        _tableHeaders.AddRange(headers);

        _tableRows.Clear();
        foreach (var row in rows)
        {
            var rowDict = new Dictionary<string, string>();
            for (int i = 0; i < headers.Length; i++)
            {
                var val = i < row.Length ? row[i] : string.Empty;
                rowDict[headers[i]] = val;
            }
            _tableRows.Add(rowDict);
        }
    }

    public void RenderSummary(string notes, decimal totalCost, decimal deposit)
    {
        _notes = notes;
        _totalCost = totalCost;
        _deposit = deposit;
    }

    public string GetResult()
    {
        var document = new
        {
            Title = _title,
            GeneratedAt = _date.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            Sections = _sections,
            Items = _tableRows,
            Summary = new
            {
                Notes = _notes,
                TotalCost = _totalCost,
                Deposit = _deposit
            }
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        return JsonSerializer.Serialize(document, options);
    }
}