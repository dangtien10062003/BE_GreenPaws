namespace GreenPaws.Business.DTOs.Staff;

public class StaffDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public string? Experience { get; set; }
    public string? Avatar { get; set; }
    public decimal Rating { get; set; }
    public SocialLinks? Social { get; set; }
}

public class SocialLinks
{
    public string? Facebook { get; set; }
    public string? Instagram { get; set; }
}
