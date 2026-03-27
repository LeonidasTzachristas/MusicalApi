using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicalApi.Data;
using MusicalApi.Helpers;
using MusicalApi.Models;

namespace MusicalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistsController : ControllerBase
    {
        private readonly ApiDbContext _dbContext;

        public ArtistsController(ApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        // GET api/artists
        [HttpGet]
        public async Task<IActionResult> GetArtists(int pageNumber=1, int pageSize=5)
        {
            var artists = await (from artist in _dbContext.Artists
                select new
                {
                    Id = artist.Id,
                    ArtistName = artist.Name,
                    Image = artist.ImageUrl
                }).ToListAsync();
            
            return Ok(artists.Skip(pageSize * (pageNumber-1)).Take(pageSize));
        }

        // GET api/artists/ArtistDetails?artistid="{id:int}"
        [HttpGet("[action]")]
        public async Task<IActionResult> ArtistDetails(int artistId)
        {
            var artistDetails = await _dbContext.Artists
                .Where(a => a.Id == artistId)
                .Include(a => a.Songs).ToListAsync();
            return  Ok(artistDetails);
        }
        
        // POST api/<ArtistsController>
        [HttpPost]
        public async Task<IActionResult> Post([FromForm]Artist artist)
        {
            var imageUrl = await FileHelper.UploadImage(artist.Image);
            artist.ImageUrl = imageUrl;
            await _dbContext.Artists.AddAsync(artist);
            await _dbContext.SaveChangesAsync();
            return Created();
        }

        
    }
}
