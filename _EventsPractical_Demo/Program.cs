
using _EventsPractical_Demo.Services;

namespace _EventsPractical_Demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Register our services (event source and sinks)
            builder.Services.AddSingleton<OrderProcessorService>(); 
            builder.Services.AddSingleton<NotificationService>();
            builder.Services.AddSingleton<LoggerService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            // Get instances of our services and set up event subscriptions
            // This part should generally be done during application startup.
            // Use app.Services.GetRequiredService to resolve services once the DI container is built.
            using (var scope = app.Services.CreateScope())
            {
                var orderProcessor = scope.ServiceProvider.GetRequiredService<OrderProcessorService>();
                var notificationService = scope.ServiceProvider.GetRequiredService<NotificationService>();
                var loggerService = scope.ServiceProvider.GetRequiredService<LoggerService>();

                // Subscribe the sinks to the source's event
                notificationService.Subscribe(orderProcessor);
                loggerService.Subscribe(orderProcessor);
            }


            app.Run();
        }
    }
}
