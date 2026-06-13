using ASPNET.Models;

namespace ASPNET.Interfaces
{

    public interface ICarRepository
    {
        public IEnumerable<Car> Cars { get; }

        public bool Add(Car c);

        public bool Delete(Car c);

        public List<Car> GetAllCars();

    }
}