using Microsoft.AspNetCore.Mvc;
using System.Net;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet("{city}")]
    public async Task<IActionResult> GetWeather(string city)
    {
        try
        {
            var result = await _weatherService.GetFormattedWeatherAsync(city);
            return Ok(new { message = result });
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound(new { error = $"Місто '{city}' не знайдено" });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { error = "Помилка зовнішнього API", details = ex.Message });
        }
    }
}