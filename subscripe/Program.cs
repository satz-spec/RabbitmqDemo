using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQSubscriber
{
    class Subscriber
    {
        static  void Main(string[] args)
        {
            // 1. Create connection factory
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };

            // 2. Create connection and channel
            using var connection =   factory.CreateConnection();
            using var channel = connection.CreateModel();

            // 3. Declare the same queue
            channel.QueueDeclare(
                queue: "demo-queue",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            // 4. Create consumer
            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($" [x] Received: {message}");
            };

            // 5. Start consuming
            channel.BasicConsume(
                queue: "demo-queue",
                autoAck: true,
                consumer: consumer);

            Console.WriteLine(" [*] Waiting for messages. Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}
