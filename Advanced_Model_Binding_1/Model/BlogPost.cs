using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Advanced_Model_Binding_1.Model
{
    public class BlogPost
    {
        [BindRequired]
        public string Title { get; set; }
        public string Content { get; set; }
    }
}
