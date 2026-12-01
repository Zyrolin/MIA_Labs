using MyWebApi.Interfaces;
using MyWebApi.Services;

namespace MyWebApi.Interfaces;

public interface IDocumentRendererFactory
{
    IDocumentRenderer CreateRenderer(string? format);
}
