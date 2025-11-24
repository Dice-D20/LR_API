using Microsoft.AspNetCore.Mvc;
using Club_Org.Service;
using Club_Org.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Club_Org.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MembershipController : ControllerBase
    {
        private readonly MembershipService _membershipService;

        public MembershipController(MembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> GetAll()
        {
            var memberships = await _membershipService.GetAllAsync();
            return Ok(memberships);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MembershipDto>> Get(Guid id)
        {
            var membership = await _membershipService.GetByIdAsync(id);
            if (membership == null)
                return NotFound();

            return Ok(membership);
        }

        [HttpPost]
        public async Task<ActionResult<MembershipDto>> Create([FromBody] MembershipDto membershipDto)
        {
            membershipDto.Id = Guid.NewGuid();
            membershipDto.JoinedAt = DateTime.UtcNow;
            await _membershipService.CreateAsync(membershipDto);
            return CreatedAtAction(nameof(Get), new { id = membershipDto.Id }, membershipDto);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] MembershipDto updated)
        {
            var existing = await _membershipService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            updated.Id = id;
            await _membershipService.UpdateAsync(id, updated);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var existing = await _membershipService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _membershipService.DeleteAsync(id);
            return NoContent();
        }
    }
}