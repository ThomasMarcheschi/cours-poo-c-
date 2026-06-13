public class TVShow : MediaItem, IExportable
{
    private int _nbSeasons;
    public int NbSeasons
    {
        get { return _nbSeasons; }
        set
        {
            if (value > 0)
                _nbSeasons = value;
            else
                throw new ArgumentException("Seasons must be postive value");
        }
    }

    public override void Show()
    {
        Console.WriteLine($"{Title} - {ReleaseYear} - {NbSeasons}");
    }

    public TVShow(string title, int releaseYear, int nbSeasons) : base(title, releaseYear)
    {
        NbSeasons = nbSeasons;
    }

    public string ExportCsv()
    {
        return $"{Title}, {NbSeasons}, {ReleaseYear}";
        // Simulate CSV export logic here
    }

    public string ExportJson()
    {
        return $"{{\"Title\": \"{Title}\", \"NbSeasons\": {NbSeasons}, \"ReleaseYear\": {ReleaseYear}}}";
        // Simulate JSON export logic here
    }
}