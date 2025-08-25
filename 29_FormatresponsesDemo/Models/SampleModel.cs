using System.ComponentModel.DataAnnotations;

namespace _29_FormatresponsesDemo.Models
{
    public class SampleModel
    {
        [Range(1,10)]
        public int Value { get; set; }
    }
}
