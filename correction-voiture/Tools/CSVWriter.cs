using System.Globalization;
using System.Threading.Tasks.Dataflow;

public class CSVWriter
{
    public static bool WriteToFile(List<Car> cars)
    {
        try
        {
            using (StreamWriter outputFile = new StreamWriter(Path.Combine(Environment.CurrentDirectory, "cars.csv")))
            {
                outputFile.WriteLine(Car.GetCSVHeader());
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

    public static List<Car> ReadFile()
    {
        List<Car> tempList = new List<Car>();

        using (StreamReader file = new StreamReader(Path.Combine(Environment.CurrentDirectory, "cars.csv")))
        {
            file.ReadLine();

            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                string[] values = line.Split(',');
                Car temp = new Car(
                    values[0], //Brand
                    values[1], //Model
                    decimal.Parse(values[2], NumberStyles.Number, CultureInfo.InvariantCulture), //Price
                    int.Parse(values[3]), // NbSeats
                    (Fuel)int.Parse(values[4])); // Fuel

                tempList.Add(temp);
            }
        }

        return tempList;
    }
}