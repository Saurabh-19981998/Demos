
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace RateLimitingDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Step 1: Configure the Rate Limiting Service
            builder.Services.AddRateLimiter(options =>
            {
                // Add a named fixed window policy
                options.AddFixedWindowLimiter("fixed", opt =>
                {
                    opt.PermitLimit = 4; // Allow 4 requests
                    opt.Window = TimeSpan.FromSeconds(12); // Per 12-second window
                    opt.QueueLimit = 2; // Queue up to 2 extra requests if the limit is reached
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                });

                // We can also define a fallback action when a request is rejected
                options.OnRejected = (context, cancellationToken) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", cancellationToken);
                    return ValueTask.CompletedTask;
                };
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseRateLimiter();

            app.MapControllers();

            app.Run();
        }
    }
}
