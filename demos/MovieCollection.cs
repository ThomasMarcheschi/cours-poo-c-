// # Exercice 5 : Mini-défi : classe MovieCollection
// Crée une classe MovieCollection avec :

// Un champ privé films de type **List<Film>** (utilise System.Collections.Generic)
// Une méthode Add(Movie m) qui ajoute un film
// Une méthode All() qui affiche tous les films
// Une méthode FindByYear(int year) qui retourne tous les films de cette année
// Une méthode MostRecent() qui retourne le film le plus récent
// Teste avec 5+ films.

public class MovieCollection
{
    private List<Movie> movies = new List<Movie>();

    public void Add(Movie m)
    {
        movies.Add(m);
    }

    public void All()
    {
        Console.WriteLine("All movies : ");
        foreach(var movie in movies)
        {
            Console.Write($"- ");
            movie.Show();
        }
    }

    public List<Movie> FindByYear(int year)
    {
        return movies.Where(m => m.ReleaseYear == year).ToList();
    }

    public Movie? MostRecent()
    {
        return movies.OrderBy(x => x.ReleaseYear).FirstOrDefault();
    }

}