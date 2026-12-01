namespace DmdStudios.Application.DTOs.Addresses;

public class AddressDto
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public string RecipientName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string BuildingNumber { get; set; } = string.Empty;

    public string? Apartment { get; set; }

    public string? PostalCode { get; set; }

    public string? AdditionalInfo { get; set; }

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}