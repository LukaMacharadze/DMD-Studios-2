namespace DmdStudios.Application.DTOs.Addresses;

public class CreateAddressRequest
{
    public string RecipientName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string BuildingNumber { get; set; } = string.Empty;

    public string? Apartment { get; set; }

    public string? PostalCode { get; set; }

    public string? AdditionalInfo { get; set; }

    public bool IsDefault { get; set; } = false;
}