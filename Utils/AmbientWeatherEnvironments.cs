using System.Net.NetworkInformation;

namespace AmbientWeatherPPGMEC.Utils
{
    public class AmbientWeatherEnvironments
    {
        public static string mqttBroker = string.Empty;
        public static int mqttPort = 1883;
        public static string mqttTopicPrefix = string.Empty;
        public static string mqttUser = string.Empty;
        public static string mqttPassword = string.Empty;

        static public void Load(IConfiguration configuration)
        {
            mqttBroker = configuration["Mqtt:Broker"] ?? "localhost";
            mqttPort = int.Parse(configuration["Mqtt:Port"] ?? "1883");
            mqttTopicPrefix = configuration["Mqtt:TopicPrefix"] ?? "estacao/clima";
            mqttUser = configuration["Mqtt:User"] ?? "";
            mqttPassword = configuration["Mqtt:Password"] ?? "";
        }
    }
}
