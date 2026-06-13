public abstract class Vehicule
{
    private string _brand = null!;

    public string Brand
    {
        get { return _brand; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Brand must not be null or empty");
            }
            _brand = value;
        }
    }

    private string _model = null!;
    public string Model
    {
        get { return _model; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Model must not be null or empty");
            }
            _model = value;
        }
    }

    private decimal _dailyPrice;

    public decimal DailyPrice
    {
        get { return _dailyPrice; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Daily price must be greater than 0");
            }
            _dailyPrice = value;
        }
    }

    public bool IsAvailable { get; set; }

    public Vehicule(string brand, string model, decimal price)
    {
        Brand = brand;
        Model = model;
        DailyPrice = price;
    }

    public abstract void ShowDetails();
    // {
    //     Console.WriteLine($"-------------");
    //     Console.WriteLine($"Brand :\t\t {Brand}");
    //     Console.WriteLine($"Model :\t\t {Model}");
    //     Console.WriteLine($"Price (/day):\t {DailyPrice}");
    //     Console.WriteLine($"{(IsAvailable ? "This car is available" : "This car is not available")}");
    //     Console.WriteLine($"-------------");
    // }

    public decimal GetPrice(int nbDays)
    {
        if (nbDays <= 0)
        {
            throw new ArgumentException("Number of days must be greater than 0");
        }
        return DailyPrice * nbDays;
    }

    public virtual string GetShortDescription()
    {
        return $"{Brand} {Model}";
    }

}