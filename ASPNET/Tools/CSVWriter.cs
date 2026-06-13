using System.Globalization;
using System.Threading.Tasks.Dataflow;
using ASPNET.Exportables;
using ASPNET.Models;

public class CSVWriter
{
    public static bool WriteToFile(List<ExportableCar> cars)
    {
        Console.WriteLine("Writing to file...");
        try
        {
            using (StreamWriter outputFile = new StreamWriter(Path.Combine(Environment.CurrentDirectory, "cars.csv")))
            {
                outputFile.WriteLine(ExportableCar.GetCSVHeader());
                foreach (var car in cars)
                {
                    outputFile.WriteLine(car.ExportAsCSV());
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
        return true;
    }

    public static List<ExportableCar> ReadFile()
    {
        Console.WriteLine("Reading from file...");
        List<ExportableCar> tempList = new List<ExportableCar>();

        using (StreamReader file = new StreamReader(Path.Combine(Environment.CurrentDirectory, "cars.csv")))
        {
            file.ReadLine();

            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                string[] values = line.Split(',');
                ExportableCar temp = new ExportableCar()
                {
                    Id = int.Parse(values[0]),
                    Model = new CarModel()
                    {
                        Model = values[2],
                        Brand = new CarBrand() { Brand = values[1], Models = new List<CarModel>() },
                        Cars = new List<Car>()
                    },
                    NbSeats = int.Parse(values[3])
                };

                tempList.Add(temp);
            }
        }

        return tempList;
    }
}