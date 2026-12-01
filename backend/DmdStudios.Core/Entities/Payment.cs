using DmdStudios.Core.Enums;

namespace DmdStudios.Core.Entities;

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "GEL";

    public string? TransactionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}