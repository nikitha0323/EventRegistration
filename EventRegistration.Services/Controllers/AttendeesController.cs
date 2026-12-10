using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendeesController : ControllerBase
    {
        private readonly AttendeeBusiness _business;

        public AttendeesController(AttendeeBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<AttendeeDto>>> GetAll(
            [FromQuery] string? search = null)
        {
            var attendees = await _business.GetAllAsync(search);

            return Ok(attendees.Select(ToDto).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AttendeeDto>> GetById(int id)
        {
            var attendee = await _business.GetByIdAsync(id);

            if (attendee == null)
            {
                return NotFound();
            }

            return Ok(ToDto(attendee));
        }

        [HttpPost]
        public async Task<ActionResult<AttendeeDto>> Create(
            AttendeeRequest request)
        {
            var attendee = new Attendee
            {
                Name = request.Name,
                Email = request.Email
            };

            var created = await _business.CreateAsync(attendee);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.AttendeeId },
                ToDto(created));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, AttendeeRequest request)
        {
            var attendee = new Attendee
            {
                Name = request.Name,
                Email = request.Email
            };

            var updated = await _business.UpdateAsync(id, attendee);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _business.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static AttendeeDto ToDto(Attendee attendee)
        {
            return new AttendeeDto
            {
                AttendeeId = attendee.AttendeeId,
                Name = attendee.Name,
                Email = attendee.Email
            };
        }
    }
}