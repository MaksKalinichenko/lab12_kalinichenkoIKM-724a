public class WeatherResponse
{
    public Main Main { get; set; } = new();
}

public class Main
{
    public double Temp { get; set; }
}