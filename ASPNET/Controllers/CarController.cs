
using ASPNET.Interfaces;
using ASPNET.Models;
using ASPNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET.Controllers
{
    public class CarController : Controller
    {
        private ILogger<CarController> _logger;

        private ICarRepository _repo;
        private List<Car> cars
        {
            get
            {
                return _repo.GetAllCars();
            }
        }

        public CarController(ILogger<CarController> logger, ICarRepository repo)
        {
            _logger = logger;
            _repo = repo;
        }

        public IActionResult Index()
        {
           
            return View(cars);
        }
   
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CarCreateVM c)
        {
            if(!ModelState.IsValid)
                return View(c);

            Car temp = new Car()
            {
                Id = -1,
                Model = new CarModel()
                {
                    Model = c.Model,
                    Brand = new CarBrand() { Brand = c.Brand, Models = new List<CarModel>() },
                    Cars = new List<Car>()
                },
                NbSeats = c.NbSeats,

            };
            _logger.Log(LogLevel.Debug, temp.Model + " created");
            _repo.Add(temp);

            return RedirectToAction("Index");
        }
    }
}