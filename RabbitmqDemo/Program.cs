using System;
using System.Text;
using RabbitMQ.Client;

class Publisher
{
    static void Main(string[] args)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost", // or your RabbitMQ server IP
            UserName = "guest",
            Password = "guest"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        // Declare a queue (idempotent – safe to call multiple times)
        channel.QueueDeclare(
            queue: "demo-queue",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        string message = "Hello RabbitMQ!";
        var body = Encoding.UTF8.GetBytes(message);

        // Publish the message
        channel.BasicPublish(
            exchange: "",
            routingKey: "demo-queue",
            basicProperties: null,
            body: body);

        Console.WriteLine($" [x] Sent: {message}");
    }
}
