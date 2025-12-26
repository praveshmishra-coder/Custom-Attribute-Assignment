namespace CustomAttributeAssignment.Services.Interfaces
{
    public interface IWeatherService
    {
        IEnumerable<WeatherForecast> GetWeather();
    }
}
