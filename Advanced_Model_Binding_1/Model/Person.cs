using System.ComponentModel.DataAnnotations;

namespace Advanced_Model_Binding_1.Model
{
    public record Person
    (
      [Required] string Name, int Age  
    );
}
