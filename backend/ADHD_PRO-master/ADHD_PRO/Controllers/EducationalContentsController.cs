using ADHD_PRO.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADHD_PRO.Api.Controllers
{
    [Route("api/contents")]
    [ApiController]
    public class EducationalContentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EducationalContentsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var items = await _context.EducationalContents
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.Category,
                    c.Source,
                    c.MediaUrl
                })
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var item = await _context.EducationalContents.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // للـ Admin لاحقًا
        [HttpPost]
        public async Task<ActionResult> Create([FromForm] CreateContentDto dto)
        {
            string? url = null;
            if (dto.MediaFile != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/contents");
                Directory.CreateDirectory(folder);
                var name = "content_" + Guid.NewGuid() + Path.GetExtension(dto.MediaFile.FileName);
                var path = Path.Combine(folder, name);
                using var s = new FileStream(path, FileMode.Create);
                await dto.MediaFile.CopyToAsync(s);
                url = $"/uploads/contents/{name}";
            }

            var content = new EducationalContent
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Source = dto.Source,
                MediaUrl = url,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.EducationalContents.Add(content);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = content.Id }, content);
        }
    }
}