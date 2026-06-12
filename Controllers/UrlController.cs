using Microsoft.AspNetCore.Mvc;
using UrlShortner.Services;
using UrlShortner.Models;

namespace UrlShortner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlController : ControllerBase
    {
        private readonly IUrlService _urlService;

        public UrlController(IUrlService urlService)
        {
            _urlService = urlService;
        }

        [HttpPost("shorten")]
        public async Task<IActionResult> Shorten([FromBody] UrlRequest request)
        {
            if (!Uri.IsWellFormedUriString(request.OriginalUrl, UriKind.Absolute))
                return BadRequest("Invalid URL");

            var result = await _urlService.ShortenUrlAsync(request.OriginalUrl);

            var baseUrl = $"{Request.Scheme}://{Request.Host}/";
            return Ok(new { ShortUrl = baseUrl + result.ShortCode });
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            var original = await _urlService.GetOriginalUrlAsync(code);

            if (original == null)
                return NotFound();

            return Redirect(original);
        }
    }

    public class UrlRequest
    {
        public string OriginalUrl { get; set; }
    }
}