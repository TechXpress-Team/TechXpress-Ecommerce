using TechXpress.Services.DTOs;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Service managing payment processing (Stripe Test Mode / Test Card / Simulated retry).
/// Records Payment attempts in DB, updates Order payment and fulfillment status.
/// </summary>
public interface IPaymentService
{
    Task<(bool Success, string Message, string? PaymentIntentId)> ProcessPaymentAsync(ProcessPaymentDto dto);
}
