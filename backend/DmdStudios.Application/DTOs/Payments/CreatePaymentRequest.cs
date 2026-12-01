namespace DmdStudios.Application.DTOs.Payments;

public class CreatePaymentRequest
{
    public int OrderId { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;
}