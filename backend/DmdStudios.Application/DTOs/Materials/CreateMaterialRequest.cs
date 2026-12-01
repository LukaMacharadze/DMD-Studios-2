namespace DmdStudios.Application.DTOs.Materials;

public class CreateMaterialRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}