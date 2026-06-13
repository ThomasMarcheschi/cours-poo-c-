// Catalogue polymorphe
// Créez une classe Collection qui :

// Contient une List<MediaItem>
// A une méthode Add(MediaItem media) qui empêche les doublons de titre
// A une méthode GetStats() retournant le nombre de films, séries et documentaires
// Bonus : 
// A une méthode FindByType<T>() qui retourne tous les médias d'un type donné (a quoi correspond le <T> ?)


public class Collection
{
    public List<MediaItem> mediaItemsList = new List<MediaItem>();

    public void Add(MediaItem media)
    {
        foreach (var mediaIem in mediaItemsList)
        {
            if (mediaIem.Title == media.Title)
            {
                throw new Exception("T'as pas le droit");
            }
        }
        mediaItemsList.Add(media);
    }

    // Correction :
    // public void Add(MediaItem item)
    // {
    //     if(mediaItemsList.FirstOrDefault(x => x.Title == item.Title) == null)
    //     {
    //         mediaItemsList.Add(item);
    //     }
    //     else
    //     {
    //         throw new Exception("T'as pas le droit");
    //     }
    // }

    // public void GetStats()
    // {
    //     int movieCount = 0;
    //     int showCount = 0;
    //     int docuCount = 0;
    //     foreach(var media in mediaItemsList)
    //     {
    //         if(media is Movie movie)
    //         {
    //             movieCount++;
    //         }
    //         if(media is TVShow show)
    //         {
    //             showCount++;
    //         }
    //         if(media is Documentary documentary)
    //         {
    //             docuCount++;
    //         }
    //     }
    //     Console.WriteLine($"il y a {movieCount} film(s)");
    //     Console.WriteLine($"il y a {showCount} série(s)");
    //     Console.WriteLine($"il y a {docuCount} documentaire(s)");
    // }

    public void GetStats()
    {
        int movieCount = mediaItemsList.Count(x => x is Movie);
        int showCount = mediaItemsList.Count(x => x is TVShow);
        int docuCount = mediaItemsList.Count(x => x is Documentary);

        Console.WriteLine($"il y a {movieCount} film(s), {showCount} série(s) et {docuCount} documentaire(s)");
    }

    public List<MediaItem> FindByType<T>()
    {
        List<MediaItem> listOfMedias = new List<MediaItem>();
        foreach (var mediaItem in mediaItemsList)
        {
            if (mediaItem is T)
            {
                listOfMedias.Add(mediaItem);
            }
        }
        return listOfMedias;
    }

    // Correction :
    // public List<MediaItem> FindByType<T>()
    // {
    //     return mediaItemsList.Where(x => x is T).ToList();
    // }
}