using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Advanced_Model_Binding_1.Model
{
    public class Instructor
    {
        [BindNever]
        public int ID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
    }
}
