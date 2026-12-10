using EventRegistration.Client.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace EventRegistration.Client.MVC.Controllers
{
    public class EventsController : Controller
    {
        private readonly HttpClient _api;

        public EventsController(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("EventApi");
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search;
            ViewBag.EventTypes = new List<EventTypeDto>();
            ViewBag.Venues = new List<VenueDto>();

            try
            {
                ViewBag.EventTypes = await _api
                    .GetFromJsonAsync<List<EventTypeDto>>("api/EventTypes")
                    ?? new List<EventTypeDto>();

                ViewBag.Venues = await _api
                    .GetFromJsonAsync<List<VenueDto>>("api/Venues")
                    ?? new List<VenueDto>();

                var url = "api/Events";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    url += "?search=" + Uri.EscapeDataString(search);
                }

                var events = await _api
                    .GetFromJsonAsync<List<EventDto>>(url);

                return View(events ?? new List<EventDto>());
            }
            catch (HttpRequestException)
            {
                ViewData["ApiError"] =
                    "Unable to load events. Check that the API is running.";

                return View(new List<EventDto>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            int eventId, EventRequest request)
        {
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(request.Title) ||
                request.Date == default ||
                request.EventTypeId <= 0 ||
                request.VenueId <= 0)
            {
                TempData["Error"] =
                    "Enter a title, valid date, event type, and venue.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = eventId == 0
                    ? await _api.PostAsJsonAsync("api/Events", request)
                    : await _api.PutAsJsonAsync(
                        $"api/Events/{eventId}", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Event saved.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to save. Check that the venue and event type still exist.";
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
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                using var response = await _api.DeleteAsync(
                    $"api/Events/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Event deleted.";
                }
                else
                {
                    TempData["Error"] = "Unable to delete the event.";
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