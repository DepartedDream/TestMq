using RabbitMQ.Client;
using System.Text;

namespace TestMq
{
    public class Program
    {
        async static Task Main(string[] args)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "demo.queue",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            Console.Write("请输入要发送的消息: ");
            var message = Console.ReadLine() ?? "hello rabbitmq";

            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "demo.queue",
                body: body);

            Console.WriteLine($"已发送: {message}");
        }
    }
}
