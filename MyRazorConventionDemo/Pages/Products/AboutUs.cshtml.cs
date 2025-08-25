using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyRazorConventionDemo.Pages.Products
{
    public class AboutUsModel : PageModel
    {
        public void OnGet()
        {
            Console.WriteLine("Page: /AboutUs executed");
        }
    }
}
