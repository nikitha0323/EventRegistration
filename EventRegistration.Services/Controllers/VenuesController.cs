using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VenuesController : ControllerBase
    {
        private readonly VenueBusiness _business;

        public VenuesController(VenueBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<VenueDto>>> GetAll(
            [FromQuery] string? search = null)
        {
            var venues = await _business.GetAllAsync(search);

            return Ok(venues.Select(ToDto).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VenueDto>> GetById(int id)
        {
            var venue = await _business.GetByIdAsync(id);

            if (venue == null)
            {
                return NotFound();
            }

            return Ok(ToDto(venue));
        }

        [HttpPost]
        public async Task<ActionResult<VenueDto>> Create(
            VenueRequest request)
        {
            var venue = new Venue
            {
                Name = request.Name,
                Address = request.Address
            };

            var created = await _business.CreateAsync(venue);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.VenueId },
                ToDto(created));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, VenueRequest request)
        {
            var venue = new Venue
            {
                Name = request.Name,
                Address = request.Address
            };

            var updated = await _business.UpdateAsync(id, venue);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _business.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The venue could not be deleted. Check whether an event still uses it.");
            }
        }

        private static VenueDto ToDto(Venue venue)
        {
            return new VenueDto
            {
                VenueId = venue.VenueId,
                Name = venue.Name,
                Address = venue.Address
            };
        }
    }
}