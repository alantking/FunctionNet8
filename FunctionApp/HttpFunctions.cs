using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AzureFunctions.Models;
using Infrastructure.Interfaces;
using Services.Interfaces;

namespace FunctionApp
{
    public class HttpFunction(IQueueService queueService, ILogger<HttpFunction> logger, IConfiguration config, IUserService userService)
    {
        private readonly ILogger<HttpFunction> _logger = logger;
        private readonly IQueueService _queueService = queueService;
        private readonly IUserService _userService = userService;
        private readonly string _queueName = config["QueueName"] ?? "";

        [Function("AddUserNameAsync")]
        public async Task<IActionResult> AddUserNameAsync([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var request = JsonSerializer.Deserialize<UserName>(requestBody);
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName))
                {
                    return new BadRequestObjectResult("Invalid request: Both FirstName and LastName are required.");
                }

                var messageId = await _userService.AddUserAsync(request, _queueName, new CancellationToken());
                _logger.LogInformation($"Request processed successfully for user {request.FirstName} {request.LastName}, messageId: {messageId}");

                return new OkObjectResult(new { Message = $"Request added to queue with messageId: {messageId}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process request.");

                return new BadRequestObjectResult(new
                {
                    Error = "Failed to push to queue.",
                    ExceptionMessage = ex.Message
                });
            }
        }
    }
}