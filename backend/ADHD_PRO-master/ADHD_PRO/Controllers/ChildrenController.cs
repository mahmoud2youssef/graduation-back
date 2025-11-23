using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/children")]
    [ApiController]
    public class ChildrenController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ChildrenController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet]
        public async Task<ActionResult<List<ChildDto>>> GetMyChildren()
        {
            var children = await _context.Children
                .Where(c => c.UserId == UserId)
                .Select(c => new ChildDto(c.Id, c.Name, c.Age, c.Gender, c.AdhdSeverity, c.ProfilePicture))
                .ToListAsync();
            return Ok(children);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChildDto>> GetChild(int id)
        {
            var child = await _context.Children
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
            if (child == null) return NotFound();
            return Ok(_mapper.Map<ChildDto>(child));
        }

        [HttpPost]
        public async Task<ActionResult> AddChild([FromForm] AddChildDto dto)
        {
            string? imageUrl = null;
            if (dto.ProfilePicture != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.ProfilePicture.FileName);
                var path = Path.Combine(folder, fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await dto.ProfilePicture.CopyToAsync(stream);
                imageUrl = $"/uploads/{fileName}";
            }

            var child = _mapper.Map<Child>(dto);
            child.UserId = UserId;
            child.ProfilePicture = imageUrl;

            _context.Children.Add(child);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetChild), new { id = child.Id }, _mapper.Map<ChildDto>(child));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChild(int id, [FromForm] UpdateChildDto dto)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
            if (child == null) return NotFound();

            if (dto.ProfilePicture != null)
            {
                // حذف الصورة القديمة
                if (!string.IsNullOrEmpty(child.ProfilePicture))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", child.ProfilePicture.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // رفع الصورة الجديدة
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.ProfilePicture.FileName);
                var path = Path.Combine(folder, fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await dto.ProfilePicture.CopyToAsync(stream);
                child.ProfilePicture = $"/uploads/{fileName}";
            }

            _mapper.Map(dto, child);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChild(int id)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
            if (child == null) return NotFound();

            _context.Children.Remove(child);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}