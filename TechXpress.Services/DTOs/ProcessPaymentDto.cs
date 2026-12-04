namespace TechXpress.Services.DTOs;

/// <summary>
/// Data transfer object holding payment submission details.
/// </summary>
public class ProcessPaymentDto
{
    public int OrderId { get; set; }
    public string PaymentMethod { get; set; } = "Card";
    public string? CardNumber { get; set; }
    public string? CardHolder { get; set; }
    public string? CardExpiry { get; set; }
    public string? Cvv { get; set; }
    public bool SimulateFailure { get; set; }
}
