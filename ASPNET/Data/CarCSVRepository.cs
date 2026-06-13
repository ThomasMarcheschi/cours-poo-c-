using ASPNET.Exportables;
using ASPNET.Interfaces;
using ASPNET.Models;

namespace ASPNET.Data
{

    public class CarCSVRepository : ICarRepository
    {
        private static List<Car> _cars = new List<Car>();

        public IEnumerable<Car> Cars {
            get => _cars;
        }

        public CarCSVRepository()
        {
            _cars = CSVWriter.ReadFile().ToList<Car>();
        }

        public bool Add(Car c)
        {
            c.Id = _cars.Count > 0 ? _cars.Max(car => car.Id) + 1 : 0;
            Console.WriteLine("Adding car to repository...");
            _cars.Add(c);

            var listTemp = new List<ExportableCar>();
            foreach (var car in _cars)            {
                listTemp.Add(new ExportableCar(car));
            }   
            

            Console.WriteLine("ListTemp:");
            foreach (var car in listTemp)            {
                Console.WriteLine(car.ExportAsCSV());
            }

            CSVWriter.WriteToFile(listTemp);
            return true;
        }

        public bool Delete(Car c)
        {
            throw new NotImplementedException();
        }

        public List<Car> GetAllCars()
        {
            return _cars as List<Car>;
        }
    }

}