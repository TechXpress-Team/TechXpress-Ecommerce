using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Service managing customer contact inquiries, complaints, and user reviews/feedback.
/// </summary>
public class SupportService : ISupportService
{
    private readonly IUnitOfWork _unitOfWork;

    public SupportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(bool Success, string Message)> SubmitContactMessageAsync(ContactMessage message)
    {
        message.CreatedAt = DateTime.UtcNow;
        message.IsResolved = false;

        await _unitOfWork.ContactMessages.AddAsync(message);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Your message has been sent successfully! Our support team will reply soon.");
    }

    public async Task<(bool Success, string Message)> SubmitFeedbackAsync(Feedback feedback)
    {
        if (feedback.Rating < 1 || feedback.Rating > 5)
        {
            return (false, "Rating must be between 1 and 5 stars.");
        }

        feedback.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Feedbacks.AddAsync(feedback);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Thank you! Your feedback and rating have been recorded.");
    }

    public async Task<IReadOnlyList<Feedback>> GetAllFeedbacksAsync()
    {
        return await _unitOfWork.Feedbacks.GetAllAsync();
    }

    public async Task<IReadOnlyList<ContactMessage>> GetAllContactMessagesAsync()
    {
        return await _unitOfWork.ContactMessages.GetAllAsync();
    }

    public async Task<bool> ResolveContactMessageAsync(int messageId)
    {
        var message = await _unitOfWork.ContactMessages.GetByIdAsync(messageId);
        if (message == null) return false;

        message.IsResolved = true;
        _unitOfWork.ContactMessages.Update(message);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
