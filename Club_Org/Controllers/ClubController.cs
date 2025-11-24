using Microsoft.AspNetCore.Mvc;
using Club_Org.Service;
using Club_Org.DTO;
using Microsoft.AspNetCore.Authorization;

namespace Club_Org.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClubController : ControllerBase
    {
        private readonly ClubService _clubService;

        public ClubController(ClubService clubService)
        {
            _clubService = clubService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClubDto>>> GetAll()
        {
            var clubs = await _clubService.GetAllAsync();
            return Ok(clubs);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ClubDto>> Get(Guid id)
        {
            var club = await _clubService.GetByIdAsync(id);
            if (club == null)
                return NotFound();

            return Ok(club);
        }

        [HttpPost]
        public async Task<ActionResult<ClubDto>> Create([FromBody] ClubDto clubDto)
        {
            clubDto.Id = Guid.NewGuid();
            await _clubService.CreateAsync(clubDto);
            return CreatedAtAction(nameof(Get), new { id = clubDto.Id }, clubDto);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ClubDto updatedDto)
        {
            var existing = await _clubService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            updatedDto.Id = id;
            await _clubService.UpdateAsync(id, updatedDto);
            return Ok(updatedDto);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var existing = await _clubService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _clubService.DeleteAsync(id);
            return NoContent();
        }
    }
}