
namespace DmdStudios.Application.DTOs.Wishlists;

public class WishlistDto
{
    public int TotalItems => Items.Count;

    public List<WishlistItemDto> Items { get; set; } = new();

    
}
