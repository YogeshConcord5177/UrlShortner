using System.ComponentModel.DataAnnotations;
namespace UrlShortner.Models;
public class UrlMapping
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string OriginalUrl {  get; set; }

    [Required]
    public string ShortCode {  get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
