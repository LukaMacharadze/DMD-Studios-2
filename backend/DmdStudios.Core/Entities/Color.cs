namespace DmdStudios.Core.Entities;

public class Color
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string HexCode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}