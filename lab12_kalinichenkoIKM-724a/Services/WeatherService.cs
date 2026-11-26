using Microsoft.Extensions.Caching.Memory;

public class WeatherService
{
    private readonly WeatherRepository _weatherRepository;
    private readonly IMemoryCache _cache;

    public WeatherService(WeatherRepository weatherRepository, IMemoryCache cache)
    {
        _weatherRepository = weatherRepository;
        _cache = cache;
    }

    public async Task<string> GetFormattedWeatherAsync(string city)
    {
        var key = $"weather_{city.ToLower()}";

        if (!_cache.TryGetValue(key, out WeatherResponse? weather))
        {
            weather = await _weatherRepository.GetWeatherAsync(city);
            _cache.Set(key, weather, TimeSpan.FromMinutes(10));
        }

        return $"Температура в {city}: {weather!.Main.Temp}°C";
    }
}