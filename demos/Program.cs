using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Movie movie1 = new Movie("Batman Begins", 2005, "Christopher Nolan", "Action", "Netflix");

            movie1.Show();

            Movie movie2 = new Movie("Inception", 2010, "Christopher nolan", "Science-Fiction", "Amazon Prime");
            movie2.Show();

            Console.WriteLine($"{movie1 == movie2}");

            Movie movie3 = new Movie("The Dark Knight", 2008, "Christopher Nolan", "Action", "HBO Max");

            movie3.Show();

            Movie movie4 = new Movie("The Dark Knight Rises", 2012, "Christopher Nolan", "Action", "Disney+");

            movie4.Show();

            TVShow tvs1 = new TVShow("The Big Bang Theory", 2007, 12);

            tvs1.Show();

            User u = new User("Sean", "sean@pandor.media");
            u.AddMovie(movie1);
            u.AddMovie(movie2);
            u.AddMovie(movie3);
            u.AddMovie(movie4);

            u.ShowList();


            Console.WriteLine($"movie2.IsMoreRecent(movie1) : {movie1.IsMoreRecent(movie2)}");

            Console.WriteLine($"movie2.IsSamePeriod(movie1) : {movie2.IsSamePeriod(movie1)}");
            Documentary d1 = new Documentary("Steve Jobs", 2012, "Biography", "La vie de Jobs");
            Documentary d2 = new Documentary("Les Pigeons à Paris", 2015, "Animal", "La vie des pigeons à Paris");


            List<MediaItem> mediaItems = new List<MediaItem>() { movie1, movie2, movie3, tvs1, d1, d2 };

            foreach (var mi in mediaItems)
            {
                if (mi is Movie movie)
                {
                    Console.Write("Film : "); movie.Show();
                }
                else if (mi is TVShow tvShow)
                {
                    Console.Write("Serie : "); tvShow.Show();
                }
                else if (mi is Documentary doc)
                {
                    Console.Write("Documentaire : "); doc.Show();
                }
                // En utilisant le mot clef "is".. préposez le "Show()" d'un "Film :", "Documentaire :" ou "Serie : 
                // "Film : Batman - Tim Burton - 1989 - Action" 

                // Sans modifier la methode Show...


            }



            // MediaItem mediaItem = new Movie("Batman", 1989, "Tim Burton", "Action");

            // mediaItem.Show();
            // Console.WriteLine(mediaItem.GetType());

            Collection collection = new Collection();
            collection.Add(movie1);
            collection.Add(movie2);
            collection.Add(movie3);
            collection.Add(tvs1);
            collection.Add(d1);
            collection.Add(d2);
            // collection.Add(movie1);
            collection.GetStats();

            Console.WriteLine("Films de la collection : ");
            collection.FindByType<Movie>().ForEach(m => m.Show());

            movie1.ExportCsv();
        }
    }
}