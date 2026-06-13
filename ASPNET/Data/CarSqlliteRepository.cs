using ASPNET.Interfaces;
using ASPNET.Models;

namespace ASPNET.Data
{
    public class CarSqlLiteRepository : ICarRepository
    {
        private readonly AppDbContext _context;

        public CarSqlLiteRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Car> Cars {
            get => _context.Cars;
        }

        public bool Add(Car c)
        {
            _context.Cars.Add(c);
            _context.SaveChanges();
            return true;
        }

        public bool Delete(Car c)
        {
            _context.Cars.Remove(c);
            _context.SaveChanges();
            return true;
        }

        public List<Car> GetAllCars()
        {
            return _context.Cars.ToList();
        }
    }
}