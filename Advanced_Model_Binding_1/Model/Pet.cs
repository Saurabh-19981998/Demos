using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Model
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //[FromQuery]
        public string Breed { get; set; }
        public bool IsVaccinated { get; set; }
    }
}
