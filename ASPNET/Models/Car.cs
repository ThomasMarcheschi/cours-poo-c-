
namespace ASPNET.Models
{
    public class Car
    {
        public int Id {get; set;}
       
       public string PlateNumber { get; set; }

       public int CarModelId { get; set; }  // Foreign key to CarModel
       public CarModel CarModel { get; set; } = null!; // Navigation property
    }
}