using TechXpress.Data.Entities;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Business service for customer support messages and platform feedback/ratings.
/// </summary>
public interface ISupportService
{
    Task<(bool Success, string Message)> SubmitContactMessageAsync(ContactMessage message);
    Task<(bool Success, string Message)> SubmitFeedbackAsync(Feedback feedback);
    Task<IReadOnlyList<Feedback>> GetAllFeedbacksAsync();
    Task<IReadOnlyList<ContactMessage>> GetAllContactMessagesAsync();
    Task<bool> ResolveContactMessageAsync(int messageId);
}
