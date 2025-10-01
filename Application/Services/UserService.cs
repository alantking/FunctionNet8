using Microsoft.Extensions.Logging;
using Infrastructure.Interfaces;
using Services.Interfaces;
using System.Text.Json;
using AzureFunctions.Models;
using Renci.SshNet.Common;
using Application.Interfaces;
using Domain.Entities;


namespace Application.Services
{

    
    

        public class UserService : IUserService
        {
            private readonly IUserDataService _userDataService;
            private readonly IQueueService _queueService;
            private readonly ILogger<UserService> _logger;

            public UserService(IUserDataService userDataService, IQueueService queueService, ILogger<UserService> logger)
            {
                _userDataService = userDataService;
                _queueService = queueService;
                _logger = logger;
            }

            public async Task<string> AddUserAsync(UserName userName, string queueName, CancellationToken token)
            {
                try
                {
                    await _userDataService.AddUserAsync(userName.FirstName, userName.LastName);
                    _logger.LogInformation("User {FirstName} {LastName} added to the database successfully.", userName.FirstName, userName.LastName);

                    string message = JsonSerializer.Serialize(userName);
                    var messageId = await _queueService.PushMessageAsync(queueName, message);

                    return messageId;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while adding the user and pushing the message to the queue.");
                    throw;
                }
            }
            public async Task UpdateSvgDataAsync(string fullName, string svgData)
            {

                try
                {
                    await _userDataService.UpdateSvgDataAsync(fullName, svgData);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while adding svgData to sqlite.");
                    throw;
                }
            }
        }
 }


