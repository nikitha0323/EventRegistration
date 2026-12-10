using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly RegistrationBusiness _business;

        public RegistrationsController(RegistrationBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<RegistrationDto>>> GetAll(
            [FromQuery] int? attendeeId = null,
            [FromQuery] int? eventId = null)
        {
            var registrations = await _business.GetAllAsync(
                attendeeId, eventId);

            return Ok(registrations.Select(ToDto).ToList());
        }

        [HttpGet("{attendeeId:int}/{eventId:int}")]
        public async Task<ActionResult<RegistrationDto>> GetById(
            int attendeeId, int eventId)
        {
            var registration = await _business.GetByIdAsync(
                attendeeId, eventId);

            if (registration == null)
            {
                return NotFound();
            }

            return Ok(ToDto(registration));
        }

        [HttpPost]
        public async Task<ActionResult<RegistrationDto>> Create(
            RegistrationRequest request)
        {
            var registration = new Registration
            {
                AttendeeId = request.AttendeeId,
                EventId = request.EventId
            };

            try
            {
                var created = await _business.CreateAsync(registration);

                return CreatedAtAction(
                    nameof(GetById),
                    new
                    {
                        attendeeId = created.AttendeeId,
                        eventId = created.EventId
                    },
                    ToDto(created));
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Registration could not be saved. Check that both IDs exist and the attendee is not already registered.");
            }
        }

        [HttpDelete("{attendeeId:int}/{eventId:int}")]
        public async Task<IActionResult> Delete(
            int attendeeId, int eventId)
        {
            var deleted = await _business.DeleteAsync(
                attendeeId, eventId);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static RegistrationDto ToDto(
            Registration registration)
        {
            return new RegistrationDto
            {
                AttendeeId = registration.AttendeeId,
                EventId = registration.EventId,
                RegistrationDate = registration.RegistrationDate
            };
        }
    }
}