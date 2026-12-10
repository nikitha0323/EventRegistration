using EventRegistration.Client.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace EventRegistration.Client.MVC.Controllers
{
    public class SettingsController : Controller
    {
        private readonly HttpClient _api;

        public SettingsController(IHttpClientFactory factory)
        {
            _api = factory.CreateClient("EventApi");
        }

        public async Task<IActionResult> Index(
            int? eventTypeId, int? configurationId)
        {
            var model = new SettingsViewModel();

            try
            {
                model.EventTypes = await _api
                    .GetFromJsonAsync<List<EventTypeDto>>("api/EventTypes")
                    ?? new();

                model.Configurations = await _api
                    .GetFromJsonAsync<List<AppConfigurationDto>>(
                        "api/Configurations")
                    ?? new();

                if (eventTypeId.HasValue)
                {
                    using var response = await _api.GetAsync(
                        $"api/EventTypes/{eventTypeId.Value}");

                    if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        ViewData["Message"] = "Event type not found.";
                    }
                    else
                    {
                        response.EnsureSuccessStatusCode();
                        model.SelectedType = await response.Content
                            .ReadFromJsonAsync<EventTypeDto>();
                    }
                }

                if (configurationId.HasValue)
                {
                    using var response = await _api.GetAsync(
                        $"api/Configurations/{configurationId.Value}");

                    if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        ViewData["Message"] = "Configuration not found.";
                    }
                    else
                    {
                        response.EnsureSuccessStatusCode();
                        model.SelectedConfiguration = await response.Content
                            .ReadFromJsonAsync<AppConfigurationDto>();
                    }
                }
            }
            catch (HttpRequestException)
            {
                ViewData["Message"] =
                    "Unable to retrieve data. Check that the API is running.";
            }

            return View(model);
        }
    }
}