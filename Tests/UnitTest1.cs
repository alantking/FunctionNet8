using AzureFunctions.Models;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Services.Interfaces;
using Services.Services;
using Xunit;

namespace Tests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserDataService> _mockUserDataService;
        private readonly Mock<IQueueService> _mockQueueService;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUserDataService = new Mock<IUserDataService>();
            _mockQueueService = new Mock<IQueueService>();
            _mockLogger = new Mock<ILogger<UserService>>();

            _userService = new UserService(
                _mockUserDataService.Object,
                _mockQueueService.Object,
                _mockLogger.Object);
        }

        [Fact]
        public async Task AddUserAsync_ValidUser_AddsUserAndPushesMessage()
        {
            var userName = new UserName { FirstName = "John", LastName = "Doe" };
            var queueName = "test-queue";
            var cancellationToken = new CancellationToken();
            var expectedMessageId = "messageId123";
            _mockUserDataService.Setup(u => u.AddUserAsync(userName.FirstName, userName.LastName))
                .Returns(Task.CompletedTask);

            _mockQueueService.Setup(q => q.PushMessageAsync(queueName, It.IsAny<string>()))
                .ReturnsAsync(expectedMessageId);

            var result = await _userService.AddUserAsync(userName, queueName, cancellationToken);
            Assert.Equal(expectedMessageId, result);
        }

        [Fact]
        public async Task AddUserAsync_UserDataServiceThrowsException_LogsErrorAndThrows()
        {
            var userName = new UserName { FirstName = "John", LastName = "Doe" };
            var queueName = "test-queue";
            var cancellationToken = new CancellationToken();
            var expectedException = new Exception("Database error");

            _mockUserDataService.Setup(u => u.AddUserAsync(userName.FirstName, userName.LastName))
                .ThrowsAsync(expectedException);

            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _userService.AddUserAsync(userName, queueName, cancellationToken));
        }
    }
}
