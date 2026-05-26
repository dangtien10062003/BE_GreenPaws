namespace GreenPaws.Business.DTOs.Service;

public class ServiceDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? Price { get; set; }
    public string? Duration { get; set; }
    public string? Image { get; set; }
}

public class ServiceDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<ServiceStep> Steps { get; set; } = new();
    public List<PricingTier> Pricing { get; set; } = new();
}

public class ServiceStep
{
    public string Icon { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}

public class PricingTier
{
    public string Size { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
}
