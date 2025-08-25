using _34_SignalRChatDemo.Hubs;

namespace _34_SignalRChatDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddSignalR();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin",
                    builder => builder
                                   // Change from AllowAnyOrigin()
                                   // You need to specify the exact origin(s) of your client.
                                   // If running index.html directly from file system, its origin is 'null'.
                                   // This is problematic with credentials.
                                   //
                                   // The BEST way to test this is to serve your HTML file via a simple web server (e.g., Live Server in VS Code, or a local http-server npm package).
                                   // Let's assume you're serving it from http://127.0.0.1:5500 for demonstration.
                                   // Add all possible origins your client might come from.
                                   .WithOrigins("http://127.0.0.1:5500", "http://localhost:5500", "null") // Add "null" for direct file system access, but this is less secure/recommended.
                                                                                                          // Ideally, use a web server.
                                   .AllowAnyHeader()
                                   .AllowAnyMethod()
                                   .AllowCredentials()); // <--- THIS IS THE CRUCIAL ADDITION
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Use CORS policy
            app.UseCors("AllowSpecificOrigin"); // Ensure this is before MapHub and MapControllers

            app.UseAuthorization();

            app.MapControllers();

            app.MapHub<ChatHub>("/chathub");

            app.Run();
        }
    }
}