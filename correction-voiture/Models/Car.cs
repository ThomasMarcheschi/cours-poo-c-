using System.Globalization;

public class Car : Vehicule, IAssurable, IServiceable, IExportable
{
    private int nbSeats;
    public int NbSeats
    {
        get { return nbSeats; }
        set
        {
            if (value > 0)
                nbSeats = value;
            else
                nbSeats = 1;
        }
    }

    public Fuel Fuel { get; set; }
    public string InsuranceCategory { get; set; } = null!;
    public int KmSinceLastService { get; set; }

    public Car(string brand, string model, decimal price, int seats, Fuel fuel) : base(brand, model, price)
    {
        NbSeats = seats;
        Fuel = fuel;
    }
    public override void ShowDetails()
    {
        Console.WriteLine("--------------------------");
        Console.WriteLine($"Brand :\t\t {Brand}");
        Console.WriteLine($"Model :\t\t {Model}");
        Console.WriteLine($"Seats :\t\t {NbSeats}");
        Console.WriteLine($"Fuel :\t\t {Fuel}");
        Console.Write($"Price (/day):\t {DailyPrice} ");

        string availableStr = IsAvailable ? "(This car is available)" : "(This car isn't available)";
        Console.WriteLine(availableStr);

        Console.WriteLine($"Insurance :\t {GetInsurancePrice()} EUR");
        Console.WriteLine($"Last Service :\t {KmSinceLastService}km ago");
        Console.WriteLine("--------------------------");
    }

    public decimal GetInsurancePrice()
    {
        return DailyPrice * 30;
    }

    public void PerformService()
    {
        KmSinceLastService = 0;
    }

    public void AddKilometers(int kms)
    {
        KmSinceLastService += kms;
    }

    public string ExportAsCSV()
    {
        return $"{Brand},{Model},{DailyPrice.ToString(CultureInfo.InvariantCulture)},{NbSeats},{(int)Fuel}";
    }

    public static string GetCSVHeader()
    {
        return "Brand,Model,DailyPrice,NbSeats,Fuel";
    }
}