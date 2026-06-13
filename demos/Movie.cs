public class Movie : MediaItem, IStreamable, IExportable
{
    private string _director;
    private string _genre;
    public string Director
    {
        get { return _director; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Director");
            _director = value;
        }
    }
    public string Genre
    {
        get { return _genre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Genre");
            _genre = value;
        }
    }


    //Constructeur parametré
    public Movie(string title, int releaseYear, string director, string genre, string plateform) : base(title, releaseYear)
    {
        _director = director;
        _genre = genre;
        Plateform = plateform;
    }

    public override void Show()
    {
        Console.WriteLine($"{Title} - {Director} - {ReleaseYear} - {Genre}");
    }

    public bool IsMoreRecent(Movie m)
    {
        return this.ReleaseYear > m.ReleaseYear;
    }

    public bool IsSamePeriod(Movie m)
    {
        return Math.Abs(this.ReleaseYear - m.ReleaseYear) <= 5;
    }

    public string Plateform { get; set; }

    public bool IsAvailableOnStreaming()
    {
        // Simulate streaming availability
        return string.IsNullOrEmpty(Plateform) ? false : true;
    }

    public string GetStreamingUrl()
    {
        // Simulate generating a streaming URL
        return $"https://streamingplatform.com/{Title.Replace(" ", "").ToLower()}";
    }

    public string ExportCsv()
    {
        return $"{Title}, {Director}, {ReleaseYear}, {Genre}, {Plateform}";
        // Simulate CSV export logic here
    }

    public string ExportJson()
    {
        return $"{{\"Title\": \"{Title}\", \"Director\": \"{Director}\", \"ReleaseYear\": {ReleaseYear}, \"Genre\": \"{Genre}\", \"Plateform\": \"{Plateform}\"}}";
        // Simulate JSON export logic here
    }
}
