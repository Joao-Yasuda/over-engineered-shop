using OverEngineeredShop.SqsHandler.Models;

namespace OverEngineeredShop.SqsHandler.Abstractions
{
    public interface IMessageProcessor
    {
        Task ProcessMessageAsync(AwsQueueMessageParams awsQueueMessage, CancellationToken cancellationToken);
    }
}
