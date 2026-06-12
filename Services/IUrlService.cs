using UrlShortner.Models;

namespace UrlShortner.Services;
public interface IUrlService
{
    Task<UrlMapping> ShortenUrlAsync(string originalUrl);
    Task<string> GetOriginalUrlAsync(string shortCode);
}
