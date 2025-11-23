
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/interactions")]
    [ApiController]
    public class InteractionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public InteractionsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpPost]
        public async Task<ActionResult> LogInteraction([FromBody] CreateInteractionDto dto)
        {
            var hasAccess = await _context.Children.AnyAsync(c => c.Id == dto.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            var interaction = _mapper.Map<Interaction>(dto);
            interaction.Timestamp = DateTime.UtcNow;

            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();

            return Created("", interaction.Id);
        }
    }
}