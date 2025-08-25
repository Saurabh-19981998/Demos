using Microsoft.AspNetCore.Mvc.ApplicationModels;
using MyRazorConventionDemo.Filters; // Make sure this namespace matches your Filters folder/file

namespace MyRazorConventionDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages(options =>
            {
     

                
               // 5. AddPageRoute: Map a custom URL to /AboutUs
                options.Conventions.AddPageRoute("Products/AboutUs", "OurCompanyInfo");
                Console.WriteLine("Convention: Mapped /AboutUs to /OurCompanyInfo");
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }

    // Custom Convention Class (similar to GlobalTemplatePageRouteModelConvention from documentation)
    // This class should ideally be in its own file (e.g., GlobalRouteParameterConvention.cs)
    // within a 'Conventions' folder, but it can also live here outside the 'Program' class.
    public class GlobalRouteParameterConvention : IPageRouteModelConvention
    {
        public void Apply(PageRouteModel model)
        {
            var selectorCount = model.Selectors.Count;
            for (var i = 0; i < selectorCount; i++)
            {
                var selector = model.Selectors[i];
                model.Selectors.Add(new SelectorModel
                {
                    AttributeRouteModel = new AttributeRouteModel
                    {
                        Order = 1, // Give it a specific order to test
                        Template = AttributeRouteModel.CombineTemplates(
                            selector.AttributeRouteModel!.Template,
                            "{globalTemplate?}"), // Adds an optional route parameter
                    }
                });
            }
            Console.WriteLine($"Convention: Added 'globalTemplate?' to {model.RelativePath}");
        }
    }
}