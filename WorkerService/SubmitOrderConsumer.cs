using MassTransit;
using static RabbiMQ.Core.SharedContracts;

namespace WorkerService
{
    public class SubmitOrderConsumer : IConsumer<SubmitOrder>
    {
        public SubmitOrderConsumer()
        {

        }

        public Task Consume(ConsumeContext<SubmitOrder> context)
        {
            var order = context.Message;


            return Task.CompletedTask;
        }
    }
}
