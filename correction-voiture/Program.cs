using System;
using System.Globalization;

namespace CarRental
{
    class Program
    {
        static List<Car> cars = new List<Car>();
        static void Main(string[] args)
        {
            cars = CSVWriter.ReadFile();
            // Vehicule v = new Vehicule("Tesla", "Model 3", 200);

            // v.ShowDetails();

            // Vehicule v2 = new Vehicule("Audi", "A4", 160);
            // v2.ShowDetails();

            // Car c1 = new Car("Tesla", "Model 3", 200, 5, Fuel.ELECTRIC);

            // Motobike b1 = new Motobike("Yamaha", "R1", 200, 1000);

            // Van v1 = new Van("Ford", "Transit", 70, 9);

            // List<Vehicule> vehicules = new List<Vehicule>() { c1, b1, v1 };

            // foreach(var v in vehicules)
            // {
            //     v.ShowDetails();
            // }

            // Console.WriteLine($"Price for 5 days : {c1.GetPrice(5)}");
            // Console.WriteLine(c1.GetShortDescription());
            // Console.WriteLine(b1.GetShortDescription());

            Console.WriteLine("Car Rental v0.1");
            Console.WriteLine("----------------------");

            bool run = true;

            while (run)
            {
                switch (Menu())
                {
                    case MenuAction.AddCar:
                        var car = AddCar();
                        cars.Add(car);
                        car.ShowDetails();
                        CSVWriter.WriteToFile(cars);
                        break;
                    case MenuAction.RemoveCar:
                        RemoveCar();
                        CSVWriter.WriteToFile(cars);
                        break;
                    case MenuAction.ListCars:
                        ListCars();
                        break;
                    case MenuAction.Exit:
                        Environment.Exit(0);
                        break;
                }
            }


        }

        public static MenuAction Menu()
        {
            Console.WriteLine("What do you want to do ?");
            Console.WriteLine("1. Add Car");
            Console.WriteLine("2. Remove Car");
            Console.WriteLine("3. List Cars");
            Console.WriteLine("4. Repeat Menu");
            Console.WriteLine("5. Exit");

            var response = 0;

            int.TryParse(Console.ReadLine(), out response);

            response--;

            if (response > (int)MenuAction.Exit)
            {
                return MenuAction.ShowMenu;
            }
            else
            {
                return (MenuAction)response;
            }

        }

        public static Car AddCar()
        {
            Car temp = new Car("temp", "temp", 1, 1, Fuel.DIESEL);

            Console.WriteLine("----- ADD CAR -----");

            while (true)
            {
                try
                {
                    Console.Write("Brand : ");
                    temp.Brand = Console.ReadLine();
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Model : ");
                    temp.Model = Console.ReadLine();
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Number of seats : ");
                    int nbSeats = -1;

                    if (!int.TryParse(Console.ReadLine(), out nbSeats))
                        throw new ArgumentException("Nb seats must be >= 1");

                    temp.NbSeats = nbSeats;
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            while (true)
            {
                try
                {
                    int tempFuel = -1;

                    Console.WriteLine("Fuel ? ");
                    Console.WriteLine("1. Diesel");
                    Console.WriteLine("2. Petrol");
                    Console.WriteLine("3. Electric");
                    Console.WriteLine("4. Hydrogen");
                    Console.WriteLine("5. Hydrogen Cell");
                    Console.WriteLine("6. Hybrid");
                    Console.WriteLine("7. GPL");

                    if (!int.TryParse(Console.ReadLine(), out tempFuel))
                        throw new ArgumentException("Value must be between 1 and 7");

                    tempFuel--;

                    if (tempFuel >= (int)Fuel.DIESEL && tempFuel <= (int)Fuel.GPL)
                    {
                        temp.Fuel = (Fuel)tempFuel;
                    }
                    else
                        throw new ArgumentException("Value must be between 1 and 7");
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            while (true)
            {
                try
                {
                    Console.Write("Daily Price : ");
                    decimal dailyPrice = -1;

                    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out dailyPrice))
                        throw new ArgumentException("Price must be a positive number");

                    temp.DailyPrice = dailyPrice;
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            return temp;

        }

        public static void ListCars(bool shortList = false, bool numbered = false)
        {
            Console.WriteLine("---- ALL CARS ----");
            int index = 0;
            foreach (var car in cars)
            {
                index++;
                if (shortList)
                {
                    string prep = numbered ? $"{index}. " : "";
                    Console.WriteLine($"{prep}{car.Brand} {car.Model}");
                }
                else
                    car.ShowDetails();
            }
        }

        public static void RemoveCar()
        {
            Console.WriteLine("---- REMOVE CAR ---- ");
            Console.WriteLine("Which car do you want to delete ?");
            ListCars(true, true);

            while (true)
            {
                try
                {
                    Console.Write("> ");
                    int removal = -1;

                    if (!int.TryParse(Console.ReadLine(), out removal))
                        throw new Exception("Please enter a numerical value");

                    removal--;
                    cars.RemoveAt(removal);

                    Console.WriteLine("Car Removed");
                    ListCars(true, true);

                    break;

                }
                catch (ArgumentOutOfRangeException e)
                {
                    Console.WriteLine("Please chose a valid value");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
    }
}
