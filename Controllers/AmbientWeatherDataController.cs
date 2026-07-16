using AmbientWeatherPPGMEC.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AmbientWeatherPPGMEC.Controllers
{
    [ApiVersion("1")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class AmbientWeatherDataController : Controller
    {
        private readonly IMqttServices _mqttService;
        public AmbientWeatherDataController(IMqttServices mqttService) { _mqttService = mqttService; }

        [HttpGet("")]
        public async Task<IActionResult> GetNewData([FromQuery] Dictionary<string, string> payload)
        {
            try
            {
                var queryParams = Request.Query;

                if (queryParams.Count == 0) { return BadRequest("No data received"); }

                Dictionary<string, string> data = queryParams.ToDictionary(q => q.Key, q => q.Value.ToString());

                await _mqttService.PublishAmbientWeatherDataAsync(data);
                
                return Ok("");

            } catch (Exception ex) {
                Console.WriteLine(ex.Message);

                return BadRequest(ex.Message);
            }

        }
        
    }
}
