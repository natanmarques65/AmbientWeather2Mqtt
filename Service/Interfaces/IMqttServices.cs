namespace AmbientWeatherPPGMEC.Service.Interfaces
{
    public interface IMqttServices
    {
        Task PublishAmbientWeatherDataAsync(Dictionary<string, string> data);
    }
}
