using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using AzureFunctions.Models;
using Infrastructure.Interfaces;
using Services.Interfaces;

namespace FunctionApp
{
    public class QueueFunctions
    {
        private readonly IHttpService _httpService;
        private readonly ILogger<QueueFunctions> _logger;
        private readonly IUserService _userService;

        public QueueFunctions(IHttpService httpService, ILogger<QueueFunctions> logger, IUserService userService)
        {
            _httpService = httpService;
            _logger = logger;
            _userService = userService;
        }

        [Function("ProcessUserFromQueueAsync")]
        public async Task ProcessUserFromQueueAsync([QueueTrigger("newuser-queue", Connection = "AzureWebJobsStorage")] string queueItem, CancellationToken token)
        {
            try
            {
                var user = JsonSerializer.Deserialize<UserName>(queueItem);

                if (user == null || string.IsNullOrEmpty(user.FirstName) || string.IsNullOrEmpty(user.LastName))
                {
                    throw new Exception("Invalid queue message: FirstName and LastName are required.");
                }

                string fullName = $"{user.FirstName}{user.LastName}";
                string svgData = await _httpService.GetSvgFromApiAsync(fullName, token);
                _logger.LogInformation($"Retrieved SVG data: {svgData}");

                await _userService.UpdateSvgDataAsync(fullName, svgData);
                _logger.LogInformation($"Updated Sqlite Table with svgdata");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing queue message: {ex.Message}");
            }
        }
    }
}
