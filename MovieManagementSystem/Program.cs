using System;
using MovieManagementSystem.Services;

namespace MovieManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieService movieService = new MovieService();

            bool exit = false;

            while (!exit)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.WriteLine("\n===== Movie Management System =====");
                Console.WriteLine("1. View Movies");
                Console.WriteLine("2. Add Movie");
                Console.WriteLine("3. Search Movie");
                Console.WriteLine("4. Delete Movie");
                Console.WriteLine("5. Update Movie");
                Console.WriteLine("6. Exit");

                Console.ResetColor();

                Console.Write("Choose an option: ");

                int choice;

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Invalid choice. Enter a number: ");
                    Console.ResetColor();
                }

                switch (choice)
                {
                    case 1:
                        movieService.ViewMovies();
                        break;

                    case 2:
                        movieService.AddMovie();
                        break;

                    case 3:
                        movieService.SearchMovie();
                        break;

                    case 4:
                        movieService.DeleteMovie();
                        break;

                    case 5:
                        movieService.UpdateMovie();
                        break;

                    case 6:
                        exit = true;

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Exiting program...");
                        Console.ResetColor();

                        break;

                    default:

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice.");
                        Console.ResetColor();

                        break;
                }
            }
        }
    }
}