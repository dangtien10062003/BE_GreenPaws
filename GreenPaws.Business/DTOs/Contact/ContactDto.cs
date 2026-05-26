namespace GreenPaws.Business.DTOs.Contact;

public class ContactRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class NewsletterRequest
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
}
