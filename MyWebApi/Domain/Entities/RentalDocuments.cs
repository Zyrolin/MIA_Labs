using MyWebApi.Interfaces;

namespace MyWebApi.Entities;

public abstract class RentalDocuments
{
    protected readonly IDocumentRenderer _documentRenderer;

    public RentalDocuments(IDocumentRenderer documentRenderer)
    {
        _documentRenderer = documentRenderer;
    }

    public abstract string Generate();
}

public class RentaContractDocument : RentalDocuments
{
    public GearRentalContract Contract { get; set; }

    public RentaContractDocument(IDocumentRenderer documentRenderer, GearRentalContract? contract = null)
        : base(documentRenderer)
    {
        Contract = contract ?? new GearRentalContract();
    }

    public override string Generate()
    {
        _documentRenderer.RenderHeader("ДОГОВІР ОРЕНДИ СПОРЯДЖЕННЯ", Contract.CreatedAt == default ? DateTime.UtcNow : Contract.CreatedAt);

        var customerInfo = new Dictionary<string, string>
        {
            ["Номер договору"] = string.IsNullOrWhiteSpace(Contract.Id) ? "б/н" : Contract.Id,
            ["Орендар"] = Contract.Customer?.FullName ?? "Не вказано",
            ["ID-картка"] = Contract.Customer?.IdCard ?? "Не вказано",
            ["Період оренди"] = $"{Contract.StartDate:yyyy-MM-dd} — {Contract.PlannedEndDate:yyyy-MM-dd} ({Contract.PlannedRentalDays} дн.)",
            ["Статус договору"] = Contract.Status.ToString()
        };
        _documentRenderer.RenderSection("Дані орендаря та договору", customerInfo);

        var headers = new[] { "ID", "Назва спорядження", "Тариф/доба", "Вартість заміни", "Стан" };
        var rows = (Contract.Items ?? []).Select(item => new[]
        {
            item?.Id ?? string.Empty,
            item?.Name ?? string.Empty,
            $"{item?.DailyRate ?? 0:F2} грн",
            $"{item?.ReplacementValue ?? 0:F2} грн",
            item?.Condition.ToString() ?? string.Empty
        }).ToList();
        _documentRenderer.RenderTable(headers, rows);

        var notes = string.IsNullOrWhiteSpace(Contract.GiftBonus) ? "Без додаткових бонусів" : $"Бонус: {Contract.GiftBonus}";
        _documentRenderer.RenderSummary(notes, Contract.TotalRentalCost, Contract.DepositAmount);

        return _documentRenderer.GetResult();
    }
}

public class GearHandoverActDocument : RentaContractDocument
{
    public GearHandoverActDocument(IDocumentRenderer documentRenderer, GearRentalContract? contract = null)
        : base(documentRenderer, contract)
    {
    }

    public override string Generate()
    {
        _documentRenderer.RenderHeader("АКТ ПРИЙОМУ-ПЕРЕДАЧІ (ВИДАЧІ) СПОРЯДЖЕННЯ", Contract.StartDate == default ? DateTime.UtcNow : Contract.StartDate);

        var handoverInfo = new Dictionary<string, string>
        {
            ["Номер договору"] = string.IsNullOrWhiteSpace(Contract.Id) ? "б/н" : Contract.Id,
            ["Отримувач"] = Contract.Customer?.FullName ?? "Не вказано",
            ["ID-картка"] = Contract.Customer?.IdCard ?? "Не вказано",
            ["Дата фактичної видачі"] = (Contract.StartDate == default ? DateTime.UtcNow : Contract.StartDate).ToString("yyyy-MM-dd HH:mm"),
            ["Технічний стан"] = "Усі позиції пройшли технічний огляд перед видачею"
        };
        _documentRenderer.RenderSection("Відомості про видачу", handoverInfo);

        var headers = new[] { "ID", "Назва спорядження", "Огляд пройдено", "Статус стану" };
        var rows = (Contract.Items ?? []).Select(item => new[]
        {
            item?.Id ?? string.Empty,
            item?.Name ?? string.Empty,
            (item?.PassedInspection ?? false) ? "Так" : "Ні",
            item?.Condition.ToString() ?? string.Empty
        }).ToList();
        _documentRenderer.RenderTable(headers, rows);

        _documentRenderer.RenderSummary("Спорядження передано орендарю у справному стані. Претензій немає.", Contract.TotalRentalCost, Contract.DepositAmount);

        return _documentRenderer.GetResult();
    }
}

public class RentaReturnsActDocument : RentaContractDocument
{
    public decimal FineAmount { get; set; }
    public decimal RefundedDeposit { get; set; }
    public string ReturnNotes { get; set; } = string.Empty;

    public RentaReturnsActDocument(IDocumentRenderer documentRenderer, GearRentalContract? contract = null)
        : base(documentRenderer, contract)
    {
        if (contract != null)
        {
            RefundedDeposit = contract.DepositAmount;
        }
    }

    public override string Generate()
    {
        _documentRenderer.RenderHeader("АКТ ПОВЕРНЕННЯ ТА ДЕФЕКТАЦІЇ СПОРЯДЖЕННЯ", Contract.ActualEndDate ?? DateTime.UtcNow);

        var returnInfo = new Dictionary<string, string>
        {
            ["Номер договору"] = string.IsNullOrWhiteSpace(Contract.Id) ? "б/н" : Contract.Id,
            ["Орендар"] = Contract.Customer?.FullName ?? "Не вказано",
            ["Планова дата повернення"] = Contract.PlannedEndDate == default ? "Не вказано" : Contract.PlannedEndDate.ToString("yyyy-MM-dd"),
            ["Фактична дата повернення"] = (Contract.ActualEndDate ?? DateTime.UtcNow).ToString("yyyy-MM-dd HH:mm"),
            ["Прострочено (днів)"] = Contract.OverdueDays.ToString(),
            ["Сума штрафу"] = $"{FineAmount:F2} грн",
            ["Повернена застава"] = $"{RefundedDeposit:F2} грн"
        };
        _documentRenderer.RenderSection("Відомості про повернення", returnInfo);

        var headers = new[] { "ID", "Назва спорядження", "Стан при поверненні", "Вартість заміни" };
        var rows = (Contract.Items ?? []).Select(item => new[]
        {
            item?.Id ?? string.Empty,
            item?.Name ?? string.Empty,
            item?.Condition.ToString() ?? string.Empty,
            $"{item?.ReplacementValue ?? 0:F2} грн"
        }).ToList();
        _documentRenderer.RenderTable(headers, rows);

        var summaryNotes = string.IsNullOrWhiteSpace(ReturnNotes)
            ? "Спорядження повернуто на склад, перевірено та прийнято."
            : ReturnNotes;

        _documentRenderer.RenderSummary(summaryNotes, Contract.TotalPayAmount, RefundedDeposit);

        return _documentRenderer.GetResult();
    }
}