using System.ComponentModel.DataAnnotations.Schema;

namespace MusicalApi.Models;

public class Album
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? ImageUrl { get; set; }

    public int ArtistId { get; set; }
    
    [NotMapped]
    public IFormFile Image { get; set; }

    // Makes 1-to-many relationship with the song table
    public ICollection<Song>? Songs { get; set; }
}