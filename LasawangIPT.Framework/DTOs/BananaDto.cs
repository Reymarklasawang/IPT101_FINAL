namespace LasawangIPT.Framework.DTOs;

public class BananaDto
{
    public int Id { get; set; }
    public string Variety { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
