
namespace SessionTimeout_WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddSession(options =>
            {
                // Configure the Idle Timeout
                options.IdleTimeout = TimeSpan.FromMinutes(20); // Session expires after 20 minutes of inactivity

                options.Cookie.HttpOnly = true; // Make the session cookie inaccessible to client-side script (security)
                options.Cookie.IsEssential = true; // Make the session cookie essential for the application to function
                options.Cookie.Name = ".MyApp.Session"; // Optional: Custom name for the session cookie
                                                        // options.IOTimeout = TimeSpan.FromMinutes(5); // Not idle timeout. It's for network I/O operations with the session store.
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

            app.UseSession();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
