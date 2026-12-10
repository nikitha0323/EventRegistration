using EventRegistration.Client.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace EventRegistration.Client.MVC.Controllers
{
    public class RegistrationsController : Controller
    {
        private readonly HttpClient _api;

        public RegistrationsController(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("EventApi");
        }

        public async Task<IActionResult> Index(
            int? attendeeId, int? eventId)
        {
            ViewBag.Attendees = new List<AttendeeDto>();
            ViewBag.Events = new List<EventDto>();

            try
            {
                ViewBag.Attendees = await _api
                    .GetFromJsonAsync<List<AttendeeDto>>("api/Attendees")
                    ?? new List<AttendeeDto>();

                ViewBag.Events = await _api
                    .GetFromJsonAsync<List<EventDto>>("api/Events")
                    ?? new List<EventDto>();

                var filters = new List<string>();

                if (attendeeId.HasValue)
                {
                    filters.Add($"attendeeId={attendeeId.Value}");
                }

                if (eventId.HasValue)
                {
                    filters.Add($"eventId={eventId.Value}");
                }

                var url = "api/Registrations";

                if (filters.Count > 0)
                {
                    url += "?" + string.Join("&", filters);
                }

                var registrations = await _api
                    .GetFromJsonAsync<List<RegistrationDto>>(url);

                return View(
                    registrations ?? new List<RegistrationDto>());
            }
            catch (HttpRequestException)
            {
                ViewData["ApiError"] =
                    "Unable to load registrations. Check that the API is running.";

                return View(new List<RegistrationDto>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RegistrationRequest request)
        {
            if (!ModelState.IsValid ||
                request.AttendeeId <= 0 || request.EventId <= 0)
            {
                TempData["Error"] = "Choose an attendee and event.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = await _api.PostAsJsonAsync(
                    "api/Registrations", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Registration created.";
                }
                else
                {
                    TempData["Error"] =
                        "Registration failed. The attendee may already be registered, or a selected record no longer exists.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Cannot connect to the API.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int attendeeId, int eventId)
        {
            try
            {
                using var response = await _api.DeleteAsync(
                    $"api/Registrations/{attendeeId}/{eventId}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Registration canceled.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to cancel the registration.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Cannot connect to the API.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}