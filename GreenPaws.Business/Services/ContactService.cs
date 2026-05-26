using GreenPaws.Business.DTOs.Contact;

namespace GreenPaws.Business.Services;

public class ContactService : IContactService
{
    public async Task<bool> SendContactAsync(ContactRequest request)
    {
        // Lưu vào database và gửi email
        return await Task.FromResult(true);
    }

    public async Task<bool> SubscribeNewsletterAsync(NewsletterRequest request)
    {
        // Lưu email vào newsletter list
        return await Task.FromResult(true);
    }
}
