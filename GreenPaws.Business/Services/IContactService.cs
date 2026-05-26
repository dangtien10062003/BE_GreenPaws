using GreenPaws.Business.DTOs.Contact;

namespace GreenPaws.Business.Services;

public interface IContactService
{
    Task<bool> SendContactAsync(ContactRequest request);
    Task<bool> SubscribeNewsletterAsync(NewsletterRequest request);
}
