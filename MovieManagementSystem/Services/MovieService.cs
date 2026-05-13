using System;
using System.Collections.Generic;
using MovieManagementSystem.Models;

namespace MovieManagementSystem.Services
{
    public class MovieService
    {
        // Movie List
        private List<Movie> movies = new List<Movie>();

        // Constructor
        public MovieService()
        {
            // Initial Movies
            movies.Add(new Movie(1, "Avatar", "Action", 2009));
            movies.Add(new Movie(2, "Titanic", "Romance", 1997));
            movies.Add(new Movie(3, "Inception", "Sci-Fi", 2010));
            movies.Add(new Movie(4, "Joker", "Drama", 2019));
            movies.Add(new Movie(5, "Frozen", "Animation", 2013));
        }

        // View Movies
        public void ViewMovies()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            if (movies.Count == 0)
            {
                Console.WriteLine("No movies available.");
                Console.ResetColor();
                return;
            }

            foreach (Movie movie in movies)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine($"ID: {movie.Id}");
                Console.WriteLine($"Title: {movie.Title}");
                Console.WriteLine($"Genre: {movie.Genre}");
                Console.WriteLine($"Year: {movie.Year}");
            }

            Console.ResetColor();
        }

        // Add Movie
        public void AddMovie()
        {
            Console.Write("Enter Movie ID: ");

            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Invalid ID. Enter a number: ");
            }

            // Check duplicate ID
            foreach (Movie movie in movies)
            {
                if (movie.Id == id)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Movie ID already exists.");
                    Console.ResetColor();
                    return;
                }
            }

            Console.Write("Enter Movie Title: ");
            string title = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("Title cannot be empty. Enter title again: ");
                title = Console.ReadLine();
            }

            Console.Write("Enter Movie Genre: ");
            string genre = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(genre))
            {
                Console.Write("Genre cannot be empty. Enter genre again: ");
                genre = Console.ReadLine();
            }

            Console.Write("Enter Movie Year: ");

            int year;

            while (!int.TryParse(Console.ReadLine(), out year))
            {
                Console.Write("Invalid year. Enter a valid number: ");
            }

            Movie newMovie = new Movie(id, title, genre, year);

            movies.Add(newMovie);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Movie added successfully.");
            Console.ResetColor();
        }

        // Search Movie
        public void SearchMovie()
        {
            Console.Write("Enter movie title: ");
            string searchTitle = Console.ReadLine();

            bool found = false;

            foreach (Movie movie in movies)
            {
                if (movie.Title.Equals(searchTitle, StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;

                    Console.WriteLine("---------------------");
                    Console.WriteLine($"ID: {movie.Id}");
                    Console.WriteLine($"Title: {movie.Title}");
                    Console.WriteLine($"Genre: {movie.Genre}");
                    Console.WriteLine($"Year: {movie.Year}");

                    Console.ResetColor();

                    found = true;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Movie not found.");
                Console.ResetColor();
            }
        }

        // Delete Movie
        public void DeleteMovie()
        {
            Console.Write("Enter movie ID to delete: ");

            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Invalid ID. Enter a valid number: ");
            }

            Movie movieToDelete = null;

            foreach (Movie movie in movies)
            {
                if (movie.Id == id)
                {
                    movieToDelete = movie;
                    break;
                }
            }

            if (movieToDelete != null)
            {
                movies.Remove(movieToDelete);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Movie deleted successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Movie not found.");
                Console.ResetColor();
            }
        }

        // Update Movie
        public void UpdateMovie()
        {
            Console.Write("Enter movie ID to update: ");

            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Invalid ID. Enter a valid number: ");
            }

            Movie movieToUpdate = null;

            foreach (Movie movie in movies)
            {
                if (movie.Id == id)
                {
                    movieToUpdate = movie;
                    break;
                }
            }

            if (movieToUpdate != null)
            {
                Console.Write("Enter new title: ");
                movieToUpdate.Title = Console.ReadLine();

                Console.Write("Enter new genre: ");
                movieToUpdate.Genre = Console.ReadLine();

                Console.Write("Enter new year: ");

                int year;

                while (!int.TryParse(Console.ReadLine(), out year))
                {
                    Console.Write("Invalid year. Enter a valid number: ");
                }

                movieToUpdate.Year = year;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Movie updated successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Movie not found.");
                Console.ResetColor();
            }
        }
    }
}