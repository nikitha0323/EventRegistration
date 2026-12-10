using EventRegistration.Client.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace EventRegistration.Client.MVC.Controllers
{
    public class VenuesController : Controller
    {
        private readonly HttpClient _api;

        public VenuesController(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("EventApi");
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search;

            var url = "api/Venues";

            if (!string.IsNullOrWhiteSpace(search))
            {
                url += "?search=" + Uri.EscapeDataString(search);
            }

            try
            {
                var venues = await _api
                    .GetFromJsonAsync<List<VenueDto>>(url);

                return View(venues ?? new List<VenueDto>());
            }
            catch (HttpRequestException)
            {
                ViewData["ApiError"] =
                    "Unable to load venues. Check that the API is running.";

                return View(new List<VenueDto>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            int venueId, VenueRequest request)
        {
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Address))
            {
                TempData["Error"] = "Enter a venue name and address.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = venueId == 0
                    ? await _api.PostAsJsonAsync("api/Venues", request)
                    : await _api.PutAsJsonAsync(
                        $"api/Venues/{venueId}", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Venue saved.";
                }
                else
                {
                    TempData["Error"] = "Unable to save the venue.";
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
                    $"api/Venues/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Venue deleted.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to delete the venue. An event may still use it.";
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