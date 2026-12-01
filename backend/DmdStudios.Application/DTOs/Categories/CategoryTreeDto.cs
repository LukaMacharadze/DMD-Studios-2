namespace DmdStudios.Application.DTOs.Categories;

public class CategoryTreeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public int? ParentId { get; set; }

    public bool IsActive { get; set; }

    public List<CategoryTreeDto> Children { get; set; } = new();
}