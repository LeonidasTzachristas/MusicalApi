using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicalApi.Data;
using MusicalApi.Helpers;
using MusicalApi.Models;

namespace MusicalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SongsController : ControllerBase
    {
        private readonly ApiDbContext _dbContext;

        public SongsController(ApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET api/songs/?pageNumber={num}&pageSize={num}
        [HttpGet]
        public async Task<IActionResult> GetAllSongs(int pageNumber=1, int pageSize=5)
        {
            var songs = await (from song in _dbContext.Songs
                    select new
                    {
                        Id = song.Id,
                        Title = song.Title,
                        Duration = song.Duration,
                        ImageUrl = song.ImageUrl,
                        AudioUrl = song.AudioUrl
                    }).ToListAsync();
            // Paging: Skip(pageSize * (pageNumber - 1)).Take(pageSize)
            return Ok(songs.Skip(pageSize * (pageNumber-1)).Take(pageSize));
        }
        
        // GET api/songs/featuredsongs
        [HttpGet("[action]")]
        public async Task<IActionResult> FeaturedSongs()
        {
            var featuredSongs = await (from song in _dbContext.Songs
                where song.IsFeatured == true
                select new
                {
                    Id = song.Id,
                    Title = song.Title,
                    Duration = song.Duration,
                    ImageUrl = song.ImageUrl,
                    AudioUrl = song.AudioUrl
                }).ToListAsync();
            
            return Ok(featuredSongs);
        }
        
        // GET api/songs/newsongs
        [HttpGet("[action]")]
        public async Task<IActionResult> NewSongs()
        {
            var newSongs = await (from song in _dbContext.Songs
                orderby song.UploadedDate descending 
                select new
                {
                    Id = song.Id,
                    Title = song.Title,
                    Duration = song.Duration,
                    ImageUrl = song.ImageUrl,
                    AudioUrl = song.AudioUrl
                }).Take(10).ToListAsync();
            
            return Ok(newSongs);
        }
        
        // GET api/songs/searchsongs?query="{query:string}"
        [HttpGet("[action]")]
        public async Task<IActionResult> SearchSongs(string query)
        {
            var songs = await (from song in _dbContext.Songs
                where song.Title.Contains(query)
                select new
                {
                    Id = song.Id, 
                    Title = song.Title, 
                    Duration = song.Duration, 
                    ImageUrl = song.ImageUrl, 
                    AudioUrl = song.AudioUrl
                }).ToListAsync();
            
            return Ok(songs);
        }
        
        // POST api/<AlbumsController>
        [HttpPost]
        public async Task<IActionResult> Post([FromForm]Song song)
        {
            var alb = await _dbContext.Albums.FindAsync(song.Id);
            if (alb == null)
            {
                var imageUrl = await FileHelper.UploadImage(song.Image);
                song.ImageUrl = imageUrl;
            }
            else
            {
                song.Image = alb.Image;
                song.ImageUrl = alb.ImageUrl;
            }
            var audioUrl = await FileHelper.UploadAudio(song.AudioFile);
            song.AudioUrl = audioUrl;
            song.UploadedDate = DateTime.Now;
            await _dbContext.Songs.AddAsync(song);
            await _dbContext.SaveChangesAsync();
            return Created();
        }
    }
}
