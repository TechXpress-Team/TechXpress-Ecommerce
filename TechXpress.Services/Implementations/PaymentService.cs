using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.DTOs;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Service managing payment processing. Supports Stripe Test Mode &amp; card simulation,
/// tracks payment attempts, and handles payment retry without needing re-entry of shipping details.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(bool Success, string Message, string? PaymentIntentId)> ProcessPaymentAsync(ProcessPaymentDto dto)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(dto.OrderId);
        if (order == null)
            return (false, "Order not found.", null);

        if (order.PaymentStatus == AppConstants.PaymentStatuses.Paid)
            return (true, "This order has already been paid.", null);

        // Check if user requested to simulate card failure or entered test failure card number
        bool isFailure = dto.SimulateFailure ||
                         (!string.IsNullOrEmpty(dto.CardNumber) && dto.CardNumber.Trim().EndsWithFailCard());

        var intentId = "pi_test_" + Guid.NewGuid().ToString("N")[..20];

        if (isFailure)
        {
            var failedPayment = new Payment
            {
                OrderId = order.OrderId,
                StripePaymentIntentId = intentId,
                Amount = order.TotalAmount,
                Currency = "EGP",
                Status = AppConstants.PaymentAttemptStatuses.Failed,
                FailureReason = "Payment authorization declined by card issuer. Please try another card.",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(failedPayment);
            order.PaymentStatus = AppConstants.PaymentStatuses.Failed;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();

            return (false, "Payment attempt was declined. You can retry with another payment card.", intentId);
        }

        // Successful Payment Attempt
        var payment = new Payment
        {
            OrderId = order.OrderId,
            StripePaymentIntentId = intentId,
            Amount = order.TotalAmount,
            Currency = "EGP",
            Status = AppConstants.PaymentAttemptStatuses.Succeeded,
            CreatedAt = DateTime.UtcNow,
            PaidAt = DateTime.UtcNow
        };

        await _unitOfWork.Payments.AddAsync(payment);
        order.PaymentStatus = AppConstants.PaymentStatuses.Paid;
        order.OrderStatus = AppConstants.OrderStatuses.Confirmed;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Payment successful. Your order has been confirmed!", intentId);
    }
}

internal static class PaymentExtensions
{
    public static bool EndsWithFailCard(this string cardNumber)
    {
        var clean = cardNumber.Replace(" ", "").Replace("-", "");
        return clean.EndsWith("0002");
    }
}
