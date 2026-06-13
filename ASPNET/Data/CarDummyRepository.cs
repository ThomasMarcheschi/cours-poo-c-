using ASPNET.Interfaces;
using ASPNET.Models;

namespace ASPNET.Data
{

    public class CarDummyRepository : ICarRepository
    {
        private static List<Car> _cars = new List<Car>()
        {
            new Car()
            {
                Id = 0,
                Model = new CarModel()
                {
                    Model = "Model 3",
                    Brand = new CarBrand() { Brand = "Tesla", Models = new List<CarModel>() },
                    Cars = new List<Car>()
                },
                NbSeats = 5
            },
            new Car()
            {
                Id = 1,
                Model = new CarModel()
                {
                    Model = "Ionic 5",
                    Brand = new CarBrand() { Brand = "Hyundai", Models = new List<CarModel>() },
                    Cars = new List<Car>()
                },
                NbSeats = 5
            }
        };
        public IEnumerable<Car> Cars { 
            get => _cars;
        }

        public bool Add(Car c)
        {
            _cars.Add(c);
            return true;
        }

        public bool Delete(Car c)
        {
            _cars.Remove(c);
            return true;
        }

        public List<Car> GetAllCars()
        {
            return _cars as List<Car>;
        }
    }
}