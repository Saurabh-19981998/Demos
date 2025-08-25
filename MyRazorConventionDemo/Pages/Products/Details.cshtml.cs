using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyRazorConventionDemo.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public int? Id { get; set; }
        public string? GlobalTemplateValue { get; set; }

        public void OnGet(int? id, string? globalTemplate)
        {
            Id = id;
            GlobalTemplateValue = globalTemplate;
            Console.WriteLine($"Page: /Products/Details - Id: {id}, GlobalTemplate: {globalTemplate}");
        }
    }
}
