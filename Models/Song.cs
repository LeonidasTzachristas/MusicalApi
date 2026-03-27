using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicalApi.Models;

public class Song
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Duration { get; set; }

    public DateTime UploadedDate { get; set; }

    public bool IsFeatured { get; set; }
    

    [NotMapped]     // Do not go to Db
    public IFormFile? Image { get; set; }        // Used to save to azure

    public string ImageUrl { get; set; } = "";

    [NotMapped]
    public IFormFile AudioFile { get; set; }        // Used to save to azure

    public string AudioUrl { get; set; } = "";
    

    public int ArtistId { get; set; }

    // A song may not be in an album so it's nullable
    public int? AlbumId { get; set; }
}