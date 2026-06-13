// # Créer la classe Utilisateur
// Crée un fichier Utilisateur.cs avec :

// Champs :
// - nom (string)
// - email (string)
// - Un champ filmsPreferes de type Film[] (tableau de 10 max)
// - Un champ nombreFilms (int) pour suivre le nombre de films ajoutés
// - Une méthode AjouterFilm(Film f) qui ajoute un film au tableau (si pas plein)
// - Une méthode AfficherListe() qui affiche tous les films préférés
// - Crée un utilisateur, ajoute les 3 films de l'exercice 1 et affiche sa liste.

public class User
{
    public string name;
    public string email;

    public Movie[] favoriteMovies = new Movie[10];
    //public List<Movie> movies = new List<Movie>();

    public int numberOfMovies = 0;

    public void AddMovie(Movie m)
    {
        // Si nombre de films inferieur à 10
        if(numberOfMovies < 10)
        {
            // J'ajoute le film
            favoriteMovies[numberOfMovies] = m;
            numberOfMovies++;
        }
    }

    public void ShowList()
    {
        Console.WriteLine($"Films préférés de {name} :");
        for(int i = 0; i < numberOfMovies; i++)
        {
            Console.Write($"{i + 1}. ");
            favoriteMovies[i].Show();
        }
    }
    public User(string name, string email)
    {
        this.name = name;
        this.email = email;
    }
}