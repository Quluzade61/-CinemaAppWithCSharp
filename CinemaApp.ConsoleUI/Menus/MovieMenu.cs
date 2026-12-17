using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;
using CinemaApp.BLL.Exceptions;
using CinemaApp.ConsoleUI.Helpers;

namespace CinemaApp.ConsoleUI.Menus
{
    public class MovieMenu
    {
        private readonly MovieService _movieService;

        public MovieMenu(MovieService movieService)
        {
            _movieService = movieService;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n----- MOVIES -----");
                Console.WriteLine("1. List       2. Search       3. Add");
                Console.WriteLine("4. Update     5. Delete       0. Back");

                int choice = ConsoleHelper.ReadInt("Selection: ");

                switch (choice)
                {
                    case 1:
                        ListMovies();
                        break;
                    case 2:
                        SearchMovies();
                        break;
                    case 3:
                        AddMovie();
                        break;
                    case 4:
                        UpdateMovie();
                        break;
                    case 5:
                        DeleteMovie();
                        break;
                    case 0:
                        return;
                    default:
                        ConsoleHelper.PrintError("Invalid selection.");
                        break;
                }
            }
        }

        private void ListMovies()
        {
            var movies = _movieService.GetAll();
            PrintMoviesTable(movies);
        }

        private void SearchMovies()
        {
            Console.WriteLine("\n----- SEARCH MOVIES -----");
            string keyword = ConsoleHelper.ReadString("Search Keyword: ");

            var results = _movieService.Search(keyword);
            PrintMoviesTable(results);
        }

        private void AddMovie()
        {
            Console.WriteLine("\n----- NEW MOVIE -----");
            var dto = new MovieDto
            {
                Title = ConsoleHelper.ReadString("Title: "),
                Genre = ConsoleHelper.ReadString("Genre: "),
                DurationMinutes = ConsoleHelper.ReadInt("Duration (minutes): "),
                AgeLimit = ConsoleHelper.ReadInt("Age Limit (0, 6, 12, 16, 18): ")
            };

            try
            {
                var added = _movieService.Add(dto);
                ConsoleHelper.PrintSuccess($"Movie Added Successfully: #{added.Id} {added.Title}");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void UpdateMovie()
        {
            Console.WriteLine("\n----- UPDATE MOVIE -----");
            ListMovies();

            int id = ConsoleHelper.ReadInt("Movie ID to Update: ");
            var existing = _movieService.GetById(id);

            if (existing == null)
            {
                ConsoleHelper.PrintError($"Movie With ID {id} Was Not Found.");
                return;
            }

            Console.WriteLine($"Current Information: {existing.Title} | {existing.Genre} | {existing.DurationMinutes} minutes | {existing.AgeLimit}+");

            var dto = new MovieDto
            {
                Id = id,
                Title = ConsoleHelper.ReadString("New Title: "),
                Genre = ConsoleHelper.ReadString("New Genre: "),
                DurationMinutes = ConsoleHelper.ReadInt("New Duration (minutes): "),
                AgeLimit = ConsoleHelper.ReadInt("New Age Limit (0, 6, 12, 16, 18): ")
            };

            try
            {
                _movieService.Update(dto);
                ConsoleHelper.PrintSuccess("Movie Updated Successfully.");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void DeleteMovie()
        {
            Console.WriteLine("\n----- DELETE MOVIE -----");
            ListMovies();

            int id = ConsoleHelper.ReadInt("Movie ID to Delete");

            try
            {
                _movieService.Delete(id);
                ConsoleHelper.PrintSuccess("Movie Deleted Successfully.");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private static void PrintMoviesTable(List<MovieDto> movies)
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("No Movies Found.");
                return;
            }

            Console.WriteLine($"\n {"Id", -4}{"Title", -22}{"Genre", -15}{"Duration", -14}{"Age"}");
            Console.WriteLine(" " + new string('-', 59));

            foreach (var movie in movies)
            {
                string duration = $"{movie.DurationMinutes} minutes";
                Console.WriteLine($" {movie.Id, -4}{movie.Title, -22}{movie.Genre, -15}{movie.DurationMinutes, -14}{movie.AgeLimit}+");
            }
        }
    }
}