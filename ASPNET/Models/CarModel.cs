using ASPNET.Models;

public class CarModel

{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CarBrandId { get; set; }  // Foreign key to CarBrand

    public int DailyPrice { get; set; }

    public int NbSeats { get; set; }

    public Fuel Fuel { get; set; }
    public CarBrand CarBrand { get; set; } = null!; // Navigation property to CarBrand

    public List<Car> Cars { get; set; } = new ();
}