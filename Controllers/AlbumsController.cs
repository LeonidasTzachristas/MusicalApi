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
    public class AlbumsController : ControllerBase
    {
        private readonly ApiDbContext _dbContext;

        public AlbumsController(ApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        // GET api/albums
        [HttpGet]
        public async Task<IActionResult> GetAlbum(int pageNumber=1, int pageSize=5)
        {
            var albums = await (from album in _dbContext.Albums
                select new
                {
                    Id = album.Id,
                    Name = album.Name,
                    ImageUrl = album.ImageUrl
                }).ToListAsync();

            return Ok(albums.Skip(pageSize * (pageNumber-1)).Take(pageSize));
        }
        
        // GET api/albums/albumdetails
        [HttpGet("[action]")]
        public async Task<IActionResult> AlbumDetails(int albumId)
        {
            var albumDetails = await _dbContext.Albums
                .Where(a => a.Id == albumId)
                .Include(a => a.Songs).ToListAsync();
            return Ok(albumDetails);
        }
        
        // POST api/<AlbumsController>
        [HttpPost]
        public async Task<IActionResult> Post([FromForm]Album album)
        {
            var imageUrl = await FileHelper.UploadImage(album.Image);
            album.ImageUrl = imageUrl;
            await _dbContext.Albums.AddAsync(album);
            await _dbContext.SaveChangesAsync();
            return Created();
        }
    }
}
