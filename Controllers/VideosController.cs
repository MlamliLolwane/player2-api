using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Player2.Contexts;
using Player2.Models;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class VideosController : ControllerBase
{
    private readonly AppDbContext _context;

    public VideosController(AppDbContext context)
    {
        _context = context;
    }

    //Get All Videos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Video>>> GetVideos()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var videos = await _context
            .Videos.Where(v => v.UserId == userId)
            .OrderBy(v => v.Id)
            .ToListAsync();

        return Ok(videos);
    }

    //Get Video By Id
    [HttpGet("{id}")]
    public async Task<ActionResult<Video>> GetVideo(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var video = await _context.Videos.FirstOrDefaultAsync(v =>
            v.Id == id && v.UserId == userId
        );

        if (video == null)
            return NotFound();

        return Ok(video);
    }

    [HttpPost("transactional")]
    public async Task<ActionResult<Video>> CreateVideoTransactional(Video video)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        // 2️⃣ Assign it to the video
        video.UserId = userId;

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            if (video.Id > 1)
            {
                var previousVideo = await _context
                    .Videos.Where(v => v.Id < video.Id && v.UserId == userId)
                    .OrderByDescending(v => v.Id)
                    .FirstOrDefaultAsync();

                if (previousVideo != null)
                {
                    previousVideo.NextVideoUrl = video.VideoUrl;
                    await _context.SaveChangesAsync();
                }
            }

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetVideo), new { id = video.Id }, video);
        }
        catch
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "An error occurred while creating the video.");
        }
    }
}
