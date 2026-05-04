namespace SchoolWebAppClient.Models;

public class SchoolClient
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Sections { get; set; }

    public string City { get; set; } = null!;

    public string Director { get; set; } = null!;

    public double Rating { get; set; }

    public string? WebSite { get; set; }
}
