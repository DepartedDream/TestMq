using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace TestMqReceiver
{
    public class Program
    {
        async static Task Main(string[] args)
        {
            var facotry = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
            using var connection = await facotry.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync
                (
                    queue: "hello",
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (sender, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"收到消息: {message}");
                await Task.CompletedTask;
            };
            await channel.BasicConsumeAsync(queue: "demo.queue", autoAck: true, consumer: consumer);
            Console.WriteLine("消费者已启动，按任意键退出...");
            Console.ReadKey();
        }
    }
}
