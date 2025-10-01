using Azure.Core;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.ComponentModel.Design;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
//using AzureFunctions.Services;
//using Infrastructure.Interfaces;
//using Infrastructure.Services;
//using Services.Interfaces;
//using Services.Services;
using SQLitePCL;

var storageConnectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
var connectionString = Environment.GetEnvironmentVariable("DbConnectionString");
var queueClientOptions = new QueueClientOptions
{
    Retry = { Delay = TimeSpan.FromSeconds(2), MaxRetries = 3, Mode = RetryMode.Exponential },
    MessageEncoding = QueueMessageEncoding.Base64
};

Batteries.Init();

var builder = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConsole();
        });

        services.AddHttpClient();
        //services.AddScoped<IHttpService, HttpService>();
        //services.AddScoped<IUserDataService, UserDataService>();
        //services.AddScoped<IUserService, UserService>();
        //services.AddTransient<IQueueService, QueueService>(_ =>
        //    new QueueService(new QueueServiceClient(storageConnectionString, queueClientOptions)));
    });

var host = builder.Build();
host.Run();