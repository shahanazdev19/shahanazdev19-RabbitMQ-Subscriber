using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;

namespace Patient_Order_Appoinment_Subscriber.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriberController : ControllerBase
    {
        private readonly MongoDBConnectionRepository _repository;
        private readonly string _queueName = "patient-queue";

        public SubscriberController(MongoDBConnectionRepository repository)
        {
            _repository = repository;
        }

        public void Start()
        {
            var factory = new ConnectionFactory
            {
                HostName = "fuji.lmq.cloudamqp.com",  // change if needed
                UserName = "polewxvz",
                Password = "d8jJLdTDwmHp8eTbu1rdAHPPH0mlaBrl"
            };
            //amqps://polewxvz:d8jJLdTDwmHp8eTbu1rdAHPPH0mlaBrl@fuji.lmq.cloudamqp.com/polewxvz
            var connection = factory.CreateConnectionAsync();
            var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var messageJson = Encoding.UTF8.GetString(body);

                try
                {
                    var patientMessage = JsonSerializer.Deserialize<PatientMessage>(messageJson);

                    if (patientMessage != null)
                    {
                        await _repository.SaveAsync(patientMessage);
                        Console.WriteLine($"✅ Saved to MongoDB: {patientMessage.PatientCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error processing message: {ex.Message}");
                }
            };

            channel.BasicConsume(queue: _queueName, autoAck: true, consumer: consumer);

            Console.WriteLine(" [*] Waiting for messages...");
        }
    }
}
