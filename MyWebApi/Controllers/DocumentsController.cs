using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Entities;
using MyWebApi.Interfaces;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IGearRentalContractRepository _contractRepository;
    private readonly IDocumentRendererFactory _rendererFactory;

    public DocumentsController(
        IGearRentalContractRepository contractRepository,
        IDocumentRendererFactory rendererFactory)
    {
        _contractRepository = contractRepository;
        _rendererFactory = rendererFactory;
    }

    [HttpGet("contract/{id}")]
    public async Task<IActionResult> GetRentalContract(string id, [FromQuery] string? format = "html", [FromQuery] bool download = false)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract is null)
        {
            return NotFound($"Договір з id='{id}' не знайдено");
        }

        var renderer = _rendererFactory.CreateRenderer(format);
        var document = new RentaContractDocument(renderer, contract);
        var content = document.Generate();

        return FormatResponse(content, format, $"contract-{id}", download);
    }

    [HttpGet("handover-act/{id}")]
    public async Task<IActionResult> GetHandoverAct(string id, [FromQuery] string? format = "html", [FromQuery] bool download = false)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract is null)
        {
            return NotFound($"Договір з id='{id}' не знайдено");
        }

        var renderer = _rendererFactory.CreateRenderer(format);
        var document = new GearHandoverActDocument(renderer, contract);
        var content = document.Generate();

        return FormatResponse(content, format, $"handover-act-{id}", download);
    }

    [HttpGet("return-act/{id}")]
    public async Task<IActionResult> GetReturnAct(
        string id, 
        [FromQuery] string? format = "html", 
        [FromQuery] bool download = false)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract is null)
        {
            return NotFound($"Договір з id='{id}' не знайдено");
        }

        var renderer = _rendererFactory.CreateRenderer(format);
        var document = new RentaReturnsActDocument(renderer, contract);
        
        var content = document.Generate();

        return FormatResponse(content, format, $"return-act-{id}", download);
    }

    private IActionResult FormatResponse(string content, string? format, string fileNameWithoutExt, bool download)
    {
        var isJson = string.Equals(format?.Trim(), "json", StringComparison.OrdinalIgnoreCase);
        var contentType = isJson ? "application/json; charset=utf-8" : "text/html; charset=utf-8";
        var extension = isJson ? "json" : "html";

        if (download)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            return File(bytes, contentType, $"{fileNameWithoutExt}.{extension}");
        }

        return Content(content, contentType);
    }
}
