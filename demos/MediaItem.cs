public abstract class MediaItem
{
    private string _title;
    public string Title
    {
        get
        {
            return _title;
        }

        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid Title");
            _title = value;
        }
    }
    private int _releaseYear;
    public int ReleaseYear
    {
        get
        {
            return _releaseYear;
        }

        set
        {
            if (value < 1888 || value > DateTime.Now.Year + 5)
                throw new ArgumentException("Invalid Date");

            _releaseYear = value;
        }
    }


    public abstract void Show();

    public MediaItem(string title, int releaseYear)
    {
        _title = title;
        _releaseYear = releaseYear;
    }
}