using EventRegistration.Client.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace EventRegistration.Client.MVC.Controllers
{
    public class AttendeesController : Controller
    {
        private readonly HttpClient _api;

        public AttendeesController(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("EventApi");
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search;
            var url = "api/Attendees";

            if (!string.IsNullOrWhiteSpace(search))
            {
                url += "?search=" + Uri.EscapeDataString(search);
            }

            try
            {
                var attendees = await _api
                    .GetFromJsonAsync<List<AttendeeDto>>(url);

                return View(attendees ?? new List<AttendeeDto>());
            }
            catch (HttpRequestException)
            {
                ViewData["ApiError"] =
                    "Unable to load attendees. Check that the API is running.";

                return View(new List<AttendeeDto>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            int attendeeId, AttendeeRequest request)
        {
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                TempData["Error"] = "Enter a name and email.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = attendeeId == 0
                    ? await _api.PostAsJsonAsync("api/Attendees", request)
                    : await _api.PutAsJsonAsync(
                        $"api/Attendees/{attendeeId}", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Attendee saved.";
                }
                else
                {
                    TempData["Error"] = "Unable to save the attendee.";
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
                    $"api/Attendees/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Attendee deleted.";
                }
                else
                {
                    TempData["Error"] = "Unable to delete the attendee.";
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