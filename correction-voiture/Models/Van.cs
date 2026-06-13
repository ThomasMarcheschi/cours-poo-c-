public class Van : Vehicule
{
    private int _volume;

    public int Volume
    {
        get { return _volume; }
        set
        {
            if (value > 0)
            {
                _volume = value;
            }
            else
            {
                _volume = 1;
            }
        }
    }


    public Van(string brand, string model, decimal price, int volume) : base(brand, model, price)
    {
        Volume = volume;
    }
    public override void ShowDetails()
    {
        Console.WriteLine($"------- VAN -------");
        Console.WriteLine($"Brand :\t\t {Brand}");
        Console.WriteLine($"Model :\t\t {Model}");
        Console.WriteLine($"Daily Price :\t {DailyPrice} €");
        Console.WriteLine($"Volume :\t {Volume} m³");
        Console.WriteLine($"{(IsAvailable ? "This van is available" : "This van is not available")}");
        Console.WriteLine($"-------------------");

    }

}