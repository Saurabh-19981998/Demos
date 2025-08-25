using Grpc.Net.Client;
using _35_GrpcDemo.Services.Gr

using _35_GrpcDemo;

namespace GrpcGreeterCLient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Create a gRPC channel, which represents a connection to the gRPC service.
            // Replace with your server's actual URL (e.g., "https://localhost:7142" from your API project's launchSettings.json)
            var channel = GrpcChannel.ForAddress("https://localhost:7142"); // **IMPORTANT: Use your server's HTTPS URL!**

            // Create a concrete gRPC client from the generated Greeter.GreeterClient type.
            var client = new Greeter.GreeterClient(channel);

            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();

            // Call the SayHelloAsync method on the client, passing a HelloRequest message.
            var response = await client.SayHelloAsync(
                new HelloRequest { Name = name });

            // Print the response message from the server.
            Console.WriteLine($"Server Response: {response.Message}");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();


        }
    }
}
