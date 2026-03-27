using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace MusicalApi.Models;

public class Artist
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Gender { get; set; }

    public string? ImageUrl { get; set; }
    
    [NotMapped]
    public IFormFile Image { get; set; }


    // Makes 1-to-many relationship with the album table
    public ICollection<Album>? Albums { get; set; }

    // Makes 1-to-many relationship with the song table
    public ICollection<Song>? Songs { get; set; }
}