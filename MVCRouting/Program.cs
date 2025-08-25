
namespace MVCRouting
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}

            app.UseHttpsRedirection();

            app.UseAuthorization();
            

            app.UseRouting();

            app.MapControllerRoute(
             name: "default",
             pattern: "{controller=Home}/{action=Index}");


            //example.com/products/Products

            //Bad Ordering 

            app.MapControllerRoute(name: "details", pattern: "products/details/{id}",
                defaults: new { controller = "Product", action = "Details" });


            app.MapControllerRoute(name:"catchall", pattern:"products/{*path}",
                 defaults: new { controller = "Product", action = "CatchAll" });



           













            app.Run();
        }
    }
}
