using AmbientWeatherPPGMEC.Service.Interfaces;
using AmbientWeatherPPGMEC.Utils;
using MQTTnet;
using System.Text.Json;

namespace AmbientWeatherPPGMEC.Service
{
    public class MqttService : IMqttServices
    {
        public MqttService() { }

        public async Task PublishAmbientWeatherDataAsync(Dictionary<string, string> data)
        {
            if(AmbientWeatherEnvironments.mqttBroker == null) { return; }

            var mqttFactory = new MqttClientFactory();
            using var mqttClient = mqttFactory.CreateMqttClient();

            var opt = mqttFactory.CreateClientOptionsBuilder()
                .WithTcpServer(AmbientWeatherEnvironments.mqttBroker, AmbientWeatherEnvironments.mqttPort)
                .WithCredentials(AmbientWeatherEnvironments.mqttUser, AmbientWeatherEnvironments.mqttPassword)
                .WithCleanSession()
                .Build();
            
            await mqttClient.ConnectAsync(opt, CancellationToken.None);

            if (!mqttClient.IsConnected)
            {
                throw new Exception("Não foi possível conectar ao Broker MQTT.");
            }

            string payloadJson = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var message = new MqttApplicationMessageBuilder()
                .WithTopic($"{AmbientWeatherEnvironments.mqttTopicPrefix}/")
                .WithPayload(payloadJson)
                .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
                .WithRetainFlag(true)
                .Build();

            await mqttClient.PublishAsync(message, CancellationToken.None);
            await mqttClient.DisconnectAsync();
        }

    }
}
