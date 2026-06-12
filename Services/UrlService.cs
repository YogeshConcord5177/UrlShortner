using UrlShortner.Models;
using UrlShortner.Data;
using Microsoft.EntityFrameworkCore;

namespace UrlShortner.Services;

public class UrlService : IUrlService
{
    private readonly AppDbContext _context;

    public UrlService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UrlMapping> ShortenUrlAsync(string originalUrl)
    {
        var existing = await _context.UrlMappings.FirstOrDefaultAsync(u  => u.OriginalUrl == originalUrl);
        if (existing != null)
        {
            return existing;
        }

        string code = Guid.NewGuid().ToString("N").Substring(0, 6);

        var mapping = new UrlMapping
        {
            OriginalUrl = originalUrl,
            ShortCode = code
        };

        _context.UrlMappings.Add(mapping);
        await _context.SaveChangesAsync();

        return mapping;
    }

    public async Task<string> GetOriginalUrlAsync(string shortCode)
    {
        var mapping = await _context.UrlMappings
            .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

        return mapping?.OriginalUrl;
    }

}
