using System.ComponentModel.DataAnnotations;

namespace SchoolAPI.Models;

public class School
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Sections { get; set; }

    [Required]
    public string City { get; set; } = null!;

    [Required]
    public string Director { get; set; } = null!;

    [Range(0, 5)]
    public double Rating { get; set; }

    [Url]
    public string? WebSite { get; set; }
}
