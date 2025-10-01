using Azure.Storage.Queues;
using Infrastructure.Interfaces;
using System.Net;


namespace Infrastructure.Messaging
{
    public class QueueService : IQueueService
    {
        readonly QueueServiceClient _queueServiceClient;

        public QueueService(QueueServiceClient queueServiceClient)
        {
            _queueServiceClient = queueServiceClient;
        }

        //Service for adding messages to a queue in azure.
        public async Task<string> PushMessageAsync(string queueName, string message)
        {
            var messageId = default(string);

            if (!string.IsNullOrWhiteSpace(message))
            {
                var queueClient = InitializeQueueClient(queueName);

                var sendRceipt = await queueClient.SendMessageAsync(message);

                messageId = sendRceipt?.Value?.MessageId;
            }

            return messageId;
        }

        public QueueClient InitializeQueueClient(string queueName)
        {
            var queueClient = default(QueueClient);

            if (!string.IsNullOrWhiteSpace(queueName))
            {
                queueClient = _queueServiceClient.GetQueueClient(queueName.ToLower());

                if (!queueClient.Exists())
                    queueClient.Create();
            }

            return queueClient;
        }
    }
}
