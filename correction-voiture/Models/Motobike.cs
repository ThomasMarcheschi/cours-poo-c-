public class Motobike : Vehicule
{
    private int _engineSize;

    public int EngineSize
    {
        get { return _engineSize; }
        set
        {
            if (value > 0)
            {
                _engineSize = value;
            }
            else
            {
                _engineSize = 1;
            }
        }
    }


    public Motobike(string brand, string model, decimal price, int engineSize) : base(brand, model, price)
    {
        EngineSize = engineSize;
    }
    public override void ShowDetails()
    {
        Console.WriteLine($"---- MOTORBIKE ----");
        Console.WriteLine($"Brand :\t\t {Brand}");
        Console.WriteLine($"Model :\t\t {Model}");
        Console.WriteLine($"Daily Price :\t {DailyPrice} €");
        Console.WriteLine($"Engine Size :\t {EngineSize} cc");
        Console.WriteLine($"{(IsAvailable ? "This motorbike is available" : "This motorbike is not available")}");
        Console.WriteLine($"-------------------");

    }

    public override string GetShortDescription()
    {
        return base.GetShortDescription() + $" ({EngineSize}cc)";
    }
}