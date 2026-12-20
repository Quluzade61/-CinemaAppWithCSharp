using Spectre.Console;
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
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]----- MOVIES -----[/]")
                        .HighlightStyle(new Style(Color.Black, Color.Cyan1))
                        .AddChoices(
                            "1. List",
                            "2. Search",
                            "3. Add",
                            "4. Update",
                            "5. Delete",
                            "0. Back"));

                switch (choice)
                {
                    case "1. List":
                        ListMovies();
                        break;
                    case "2. Search":
                        SearchMovies();
                        break;
                    case "3. Add":
                        AddMovie();
                        break;
                    case "4. Update":
                        UpdateMovie();
                        break;
                    case "5. Delete":
                        DeleteMovie();
                        break;
                    case "0. Back":
                        return;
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
            ConsoleHelper.PrintHeader("SEARCH MOVIES");
            string keyword = ConsoleHelper.ReadString("Search Keyword: ");

            var results = _movieService.Search(keyword);
            PrintMoviesTable(results);
        }

        private void AddMovie()
        {
            ConsoleHelper.PrintHeader("NEW MOVIE");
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
            ConsoleHelper.PrintHeader("UPDATE MOVIE");
            ListMovies();

            int id = ConsoleHelper.ReadInt("Movie ID to Update: ");
            var existing = _movieService.GetById(id);

            if (existing == null)
            {
                ConsoleHelper.PrintError($"Movie With ID {id} Was Not Found.");
                return;
            }

            AnsiConsole.MarkupLine(
                $"[grey]Current:[/] {Markup.Escape(existing.Title)} | {Markup.Escape(existing.Genre)} | {existing.DurationMinutes} min | {existing.AgeLimit}+");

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
            ConsoleHelper.PrintHeader("DELETE MOVIE");
            ListMovies();

            int id = ConsoleHelper.ReadInt("Movie ID to Delete: ");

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

        public static void PrintMoviesTable(List<MovieDto> movies)
        {
            if (movies.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No movies found.[/]");
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            table.AddColumn("[bold]Id[/]");
            table.AddColumn("[bold]Title[/]");
            table.AddColumn("[bold]Genre[/]");
            table.AddColumn(new TableColumn("[bold]Duration[/]").RightAligned());
            table.AddColumn(new TableColumn("[bold]Age[/]").Centered());

            foreach (var movie in movies)
            {
                string ageColor = movie.AgeLimit >= 16 ? "red" : movie.AgeLimit >= 12 ? "yellow" : "green";

                table.AddRow(
                    $"[grey]#{movie.Id}[/]",
                    Markup.Escape(movie.Title),
                    Markup.Escape(movie.Genre),
                    $"{movie.DurationMinutes} min",
                    $"[{ageColor}]{movie.AgeLimit}+[/]");
            }

            AnsiConsole.Write(table);
        }
    }
}