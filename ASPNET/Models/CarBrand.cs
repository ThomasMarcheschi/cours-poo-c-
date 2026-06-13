using ASPNET.Models;

namespace ASPNET.Models
{
    public class CarBrand
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CarModel> Models { get; set; } = new ();
    }
}