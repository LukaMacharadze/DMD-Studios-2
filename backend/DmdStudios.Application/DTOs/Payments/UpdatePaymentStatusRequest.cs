namespace DmdStudios.Application.DTOs.Payments;

public class UpdatePaymentStatusRequest
{
    public string Status { get; set; } = string.Empty;

    public string? TransactionId { get; set; }
}