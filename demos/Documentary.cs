public class Documentary : MediaItem, IExportable
{
    private string _type;
    public string Type
    {
        get { return _type; }
        set { _type = value; }
    }

    private string _theme;
    public string Theme
    {
        get { return _theme; }
        set { _theme = value; }
    }

    public bool IsBiography
    {
        get
        {
            return _type == "Biography";
        }
    }

    public Documentary(string title, int releaseYear, string type, string theme) : base(title, releaseYear)
    {
        _type = type;
        _theme = theme;
    }

    public override void Show()
    {
        Console.WriteLine($"{Title} - {Theme} - {ReleaseYear} - {Type}");
    }

    public string ExportCsv()
    {
        return $"{Title}, {Theme}, {ReleaseYear}, {Type}";
        // Simulate CSV export logic here
    }

    public string ExportJson()
    {
        return $"{{\"Title\": \"{Title}\", \"Theme\": \"{Theme}\", \"ReleaseYear\": {ReleaseYear}, \"Type\": \"{Type}\"}}";
        // Simulate JSON export logic here
    }

}