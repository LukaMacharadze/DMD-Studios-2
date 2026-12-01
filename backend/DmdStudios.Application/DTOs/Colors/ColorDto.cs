namespace DmdStudios.Application.DTOs.Colors;

public class ColorDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string HexCode { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}