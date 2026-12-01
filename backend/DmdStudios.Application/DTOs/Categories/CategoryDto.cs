namespace DmdStudios.Application.DTOs.Categories;

public class CategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int? ParentId { get; set; }

    public string? ParentName { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}